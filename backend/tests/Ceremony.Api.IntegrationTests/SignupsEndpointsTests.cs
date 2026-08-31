using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ceremony.Application.Auth;
using Ceremony.Application.Signups;
using FluentAssertions;

namespace Ceremony.Api.IntegrationTests;

public sealed class SignupsEndpointsTests(CeremonyApiFactory factory) : IClassFixture<CeremonyApiFactory>
{
    private readonly CeremonyApiFactory _factory = factory;

    private async Task<HttpClient> AuthedAsync()
    {
        var c = _factory.CreateClient();
        var resp = await c.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("sa@system.local", "Admin@123"));
        var body = await resp.Content.ReadFromJsonAsync<LoginResponse>();
        var x = _factory.CreateClient();
        x.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
        return x;
    }

    [Fact]
    public async Task GET_signups_without_token_returns_401()
    {
        var resp = await _factory.CreateClient().GetAsync("/api/v1/signups");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_signups_with_year_filter_returns_200_with_shape()
    {
        var client = await AuthedAsync();
        var resp = await client.GetAsync("/api/v1/signups?year=110");  // 任挑一個歷史年份
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await resp.Content.ReadFromJsonAsync<SignupListResponse>();
        body.Should().NotBeNull();
        body!.Items.Should().NotBeNull();
        body.Page.Should().Be(1);
        body.Items.Count.Should().BeLessThanOrEqualTo(body.PageSize, because: "一批不會超過 pageSize");
        body.Total.Should().BeGreaterThanOrEqualTo(body.Items.Count,
            because: "2026-08-31 起 Total 是符合條件的真總數，不再等於這一批的筆數");
    }

    [Fact]
    public async Task GET_signups_with_searchKey_but_no_scope_returns_unfiltered_AND_set()
    {
        var client = await AuthedAsync();
        // 給 searchKey 但所有 scope* 都 false → OR 群組應略過，只有 AND 條件生效
        var resp = await client.GetAsync("/api/v1/signups?year=120&searchKey=test");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<SignupListResponse>();
        body.Should().NotBeNull();
    }

    [Fact]
    public async Task GET_signups_with_sentinel_values_treated_as_unset()
    {
        var client = await AuthedAsync();
        // -1 SignupType + 0 編號起迄 + Guid.Empty CeremonyCategoryId 都應被 normalize 掉
        var resp = await client.GetAsync($"/api/v1/signups?year=115&signupType=-1&numberStart=0&numberEnd=0&ceremonyCategoryId={Guid.Empty}");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<SignupListResponse>();
        body.Should().NotBeNull();
    }

    /// <summary>
    /// 分頁的正確性：全序（無漏列/無重複）、total 語意、clamp、sortDesc，以及匯出不被分頁截斷。
    /// </summary>
    /// <remarks>
    /// 2026-08-31 報名搜尋改為捲到底續載。分頁本身不難，難的是「ORDER BY 沒有唯一 tiebreaker
    /// 就會漏列/重複列」——那是靜默的錯誤，只有逐頁走完再比對集合才驗得出來，所以這裡自己種資料
    /// （專用年份 995，避開 996 move / 997 insert-shift）而不是靠現有資料。
    /// </remarks>
    [Fact]
    public async Task GET_signups_paging_is_stable_and_export_is_not_truncated()
    {
        var client = await AuthedAsync();

        var believerName = $"itest_pg_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believerResp = await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            mailAddress = "整合測試地址",
        });
        believerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var believer = await believerResp.Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 995;
        const int signupType = 1;
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");  // 春季

        const int seeded = 5;
        for (var i = 0; i < seeded; i++)
        {
            var r = await client.PostAsJsonAsync("/api/v1/signups", new
            {
                year,
                ceremonyCategoryId = ceremonyId,
                signupType,
                believerId = believer!.Id,
                name = $"{believerName}_{i}",
                mailAddress = "整合測試地址",
            });
            r.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        // 帶上本次執行專屬的姓名關鍵字：年份 995 會累積歷次執行的資料，只靠年份的話「一次取完」
        // 其實只是前 N 筆，反向比對就會假紅。加了 searchKey 之後這一組恰好是剛種的 5 筆。
        var group = $"year={year}&ceremonyCategoryId={ceremonyId}&signupType={signupType}"
                  + $"&searchKey={believerName}&scopeName=true";

        async Task<SignupListResponse> PageAsync(string extra)
            => (await (await client.GetAsync($"/api/v1/signups?{group}&{extra}"))
                .Content.ReadFromJsonAsync<SignupListResponse>())!;

        // 1. total 是真總數而非這一批的筆數
        var first = await PageAsync("page=1&pageSize=2");
        first.Items.Should().HaveCount(2);
        first.Page.Should().Be(1);
        first.PageSize.Should().Be(2);
        first.Total.Should().Be(seeded, because: "Total 是符合條件的全部，不是這一批");

        // 2. page > 1 不重算 total（省掉每批一次無謂的掃描）
        var second = await PageAsync("page=2&pageSize=2");
        second.Total.Should().BeNull(because: "續載時 total 已經定住，第二批之後刻意不算");
        second.Items.Should().HaveCount(2);
        second.Items.Select(i => i.Id).Should().NotIntersectWith(first.Items.Select(i => i.Id));

        // 3. 全序：逐頁走完 == 一次取完，且無重複。ORDER BY 少了 SignupID tiebreaker 這條就會紅
        var whole = await PageAsync($"page=1&pageSize={seeded * 4}");
        whole.Items.Should().HaveCount(seeded, because: "searchKey 讓這一組就是剛種的那幾筆");
        var walked = new List<Guid>();
        for (var page = 1; page <= whole.Items.Count; page++)
            walked.AddRange((await PageAsync($"page={page}&pageSize=1")).Items.Select(i => i.Id));

        walked.Should().OnlyHaveUniqueItems(because: "分頁不該重複回同一列");
        walked.Should().BeEquivalentTo(whole.Items.Select(i => i.Id), because: "分頁不該漏列");
        walked.Should().Equal(whole.Items.Select(i => i.Id), because: "逐頁順序要與一次取完完全一致");

        // 4. 同一頁連打三次結果逐字相同（排序具決定性）
        var repeats = new List<IReadOnlyList<Guid>>();
        for (var i = 0; i < 3; i++)
            repeats.Add((await PageAsync("page=1&pageSize=3")).Items.Select(x => x.Id).ToList());
        repeats[1].Should().Equal(repeats[0]);
        repeats[2].Should().Equal(repeats[0]);

        // 5. sortDesc 整組反向
        var desc = await PageAsync($"page=1&pageSize={seeded * 4}&sortDesc=true");
        desc.Items.Select(i => i.Id).Should().Equal(whole.Items.Select(i => i.Id).Reverse());

        // 6. pageSize 超範圍被 clamp 而不是回 400
        var clamped = await PageAsync("page=1&pageSize=99999");
        clamped.PageSize.Should().Be(SignupQueryNormalizer.MaxPageSize);
        var zero = await PageAsync("page=0&pageSize=0");
        zero.Page.Should().Be(1);
        zero.PageSize.Should().Be(SignupQueryNormalizer.DefaultPageSize);

        // 7. 匯出走 SearchAllAsync，不受 pageSize 影響——這條紅了就代表使用者會拿到少幾筆的 Excel
        var exportResp = await client.PostAsJsonAsync(
            "/api/v1/signups/export",
            new SignupSearchQuery(
                Year: year, CeremonyCategoryId: ceremonyId, SignupType: signupType,
                SearchKey: believerName, ScopeName: true, PageSize: 2));
        exportResp.StatusCode.Should().Be(HttpStatusCode.OK);

        using var workbook = new ClosedXML.Excel.XLWorkbook(
            new MemoryStream(await exportResp.Content.ReadAsByteArrayAsync()));
        workbook.Worksheet(1).LastRowUsed()!.RowNumber()
            .Should().Be(whole.Items.Count, because: "匯出無 header row，列數就是筆數；pageSize 不該截斷它");
    }

    [Fact]
    public async Task GET_signup_by_unknownId_returns_404_verbatim()
    {
        var client = await AuthedAsync();
        var resp = await client.GetAsync($"/api/v1/signups/{Guid.NewGuid()}");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().Contain("SIGNUP_NOT_FOUND").And.Contain("找不到報名");
    }

    [Fact]
    public async Task GET_signup_logs_unknownId_returns_200_empty()
    {
        var client = await AuthedAsync();
        var resp = await client.GetAsync($"/api/v1/signups/{Guid.NewGuid()}/logs");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<SignupLogListResponse>();
        body.Should().NotBeNull();
        body!.Total.Should().Be(0);
        body.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task POST_signup_empty_name_returns_400()
    {
        var client = await AuthedAsync();
        var req = new
        {
            year = 115,
            ceremonyCategoryId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d"),  // 春季 固定根
            signupType = 1,
            believerId = Guid.NewGuid(),
            name = "",
            mailAddress = "addr",
        };
        var resp = await client.PostAsJsonAsync("/api/v1/signups", req);
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().Contain("VALIDATION_REQUIRED").And.Contain("請輸入姓名");
    }

    [Fact]
    public async Task POST_signup_invalid_signupType_returns_400()
    {
        var client = await AuthedAsync();
        var req = new
        {
            year = 115,
            ceremonyCategoryId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d"),
            signupType = 99,
            believerId = Guid.NewGuid(),
            name = "X",
            mailAddress = "addr",
        };
        var resp = await client.PostAsJsonAsync("/api/v1/signups", req);
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().Contain("報名類型錯誤");
    }

    [Fact]
    public async Task POST_signup_unknownBeliever_returns_404()
    {
        var client = await AuthedAsync();
        var req = new
        {
            year = 115,
            ceremonyCategoryId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d"),
            signupType = 1,
            believerId = Guid.NewGuid(),
            name = "X",
            mailAddress = "addr",
        };
        var resp = await client.PostAsJsonAsync("/api/v1/signups", req);
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().Contain("BELIEVER_NOT_FOUND");
    }

    [Fact]
    public async Task PUT_signup_unknownId_returns_404()
    {
        var client = await AuthedAsync();
        var req = new
        {
            year = 999,
            ceremonyCategoryId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d"),
            signupType = 1,
            believerId = Guid.NewGuid(),
            name = "X",
            mailAddress = "addr",
            customNumber = 1,
        };
        var resp = await client.PutAsJsonAsync($"/api/v1/signups/{Guid.NewGuid()}", req);
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_signup_unknownId_returns_404()
    {
        var client = await AuthedAsync();
        var resp = await client.DeleteAsync($"/api/v1/signups/{Guid.NewGuid()}");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_export_returns_xlsx_attachment()
    {
        var client = await AuthedAsync();
        var resp = await client.PostAsJsonAsync("/api/v1/signups/export", new SignupSearchQuery(Year: 115, SignupType: 1));
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        resp.Content.Headers.ContentType?.MediaType.Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        resp.Content.Headers.ContentDisposition?.FileName.Should().StartWith("signups-");

        var bytes = await resp.Content.ReadAsByteArrayAsync();
        bytes.Length.Should().BeGreaterThan(100, "xlsx 含 OPC zip header + sheet xml，最少數百 byte");
        // xlsx 是 ZIP 開頭 0x50 0x4B
        bytes[0].Should().Be(0x50);
        bytes[1].Should().Be(0x4B);
    }

    [Fact]
    public async Task POST_insert_shift_inserts_at_number_and_shifts_subsequent_by_one()
    {
        var client = await AuthedAsync();

        var believerName = $"itest_ins_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believerResp = await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            mailAddress = "整合測試地址",
        });
        believerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var believer = await believerResp.Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 997;                                                    // 專用年份，避開真實資料
        const int signupType = 1;
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");     // 春季

        object Body(string name, int? customNumber = null) => new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType,
            believerId = believer!.Id,
            name,
            mailAddress = "整合測試地址",
            customNumber,
        };

        async Task<SignupListItem> PostAsync(string url, object body)
        {
            var r = await client.PostAsJsonAsync(url, body);
            r.StatusCode.Should().Be(HttpStatusCode.Created);
            return (await r.Content.ReadFromJsonAsync<SignupListItem>())!;
        }

        async Task<int?> NumberOfAsync(Guid id)
        {
            var r = await client.GetAsync($"/api/v1/signups/{id}");
            r.StatusCode.Should().Be(HttpStatusCode.OK);
            return (await r.Content.ReadFromJsonAsync<SignupListItem>())!.Number;
        }

        // 1. 自動配 3 筆連號（a, a+1, a+2）——不假設起始值，實測捕捉
        var s1 = await PostAsync("/api/v1/signups", Body("插入測試一"));
        var s2 = await PostAsync("/api/v1/signups", Body("插入測試二"));
        var s3 = await PostAsync("/api/v1/signups", Body("插入測試三"));
        var a = s1.Number!.Value;
        s2.Number.Should().Be(a + 1);
        s3.Number.Should().Be(a + 2);

        // 2. 在中間位置（a+1）插入 → 新筆取得 a+1，原 a+1/a+2 各 +1 順移
        var inserted = await PostAsync("/api/v1/signups/insert-shift", Body("插入的新報名", customNumber: a + 1));
        inserted.Number.Should().Be(a + 1, because: "插入位置編號");

        // 3. 驗證順移：a 不動、原 a+1 → a+2、原 a+2 → a+3
        (await NumberOfAsync(s1.Id)).Should().Be(a, because: "小於插入位置，不動");
        (await NumberOfAsync(s2.Id)).Should().Be(a + 2, because: "原 a+1 應 +1");
        (await NumberOfAsync(s3.Id)).Should().Be(a + 3, because: "原 a+2 應 +1");

        // 4. 新插入筆有對應 SignupLog（Number = a+1）
        var logsResp = await client.GetAsync($"/api/v1/signups/{inserted.Id}/logs");
        logsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var logs = await logsResp.Content.ReadFromJsonAsync<SignupLogListResponse>();
        logs!.Total.Should().Be(1);
        logs.Items[0].Number.Should().Be(a + 1);
    }

    /// <summary>
    /// 移動插入至…（右鍵移位）：上移 / 下移 / 同號 no-op / 超出範圍擋下 / 他群組不受影響 / 不寫歷程。
    /// </summary>
    [Fact]
    public async Task POST_move_number_reorders_within_group_without_leaving_gaps()
    {
        var client = await AuthedAsync();

        var believerName = $"itest_mv_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believerResp = await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            mailAddress = "整合測試地址",
        });
        believerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var believer = await believerResp.Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 996;                                                    // 專用年份，避開真實資料與 insert-shift 的 997
        const int signupType = 1;
        const int otherSignupType = 3;                                           // 同年同法會的另一群組，用來驗證隔離
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");     // 春季

        object Body(string name, int type = signupType) => new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType = type,
            believerId = believer!.Id,
            name,
            mailAddress = "整合測試地址",
        };

        async Task<SignupListItem> CreateAsync(string name, int type = signupType)
        {
            var r = await client.PostAsJsonAsync("/api/v1/signups", Body(name, type));
            r.StatusCode.Should().Be(HttpStatusCode.Created);
            return (await r.Content.ReadFromJsonAsync<SignupListItem>())!;
        }

        async Task<int?> NumberOfAsync(Guid id)
        {
            var r = await client.GetAsync($"/api/v1/signups/{id}");
            r.StatusCode.Should().Be(HttpStatusCode.OK);
            return (await r.Content.ReadFromJsonAsync<SignupListItem>())!.Number;
        }

        async Task<HttpResponseMessage> MoveAsync(Guid id, int target)
            => await client.PostAsJsonAsync($"/api/v1/signups/{id}/move-number", new { targetNumber = target });

        // 1. 自動配 5 筆連號 a..a+4（不假設起始值，實測捕捉）
        var s1 = await CreateAsync("移動測試一");
        var s2 = await CreateAsync("移動測試二");
        var s3 = await CreateAsync("移動測試三");
        var s4 = await CreateAsync("移動測試四");
        var s5 = await CreateAsync("移動測試五");
        var a = s1.Number!.Value;
        s5.Number.Should().Be(a + 4);

        // 另一報名類型的一筆（同年同法會）——移動不該碰到它
        var other = await CreateAsync("他類型不動", otherSignupType);
        var otherNumber = other.Number!.Value;

        // 2. 上移：把 a+4 移到 a+1 → 該筆佔 a+1，原 a+1..a+3 各 +1
        var upResp = await MoveAsync(s5.Id, a + 1);
        upResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await upResp.Content.ReadFromJsonAsync<SignupListItem>())!.Number.Should().Be(a + 1);

        (await NumberOfAsync(s1.Id)).Should().Be(a, because: "在目標之前，不動");
        (await NumberOfAsync(s2.Id)).Should().Be(a + 2);
        (await NumberOfAsync(s3.Id)).Should().Be(a + 3);
        (await NumberOfAsync(s4.Id)).Should().Be(a + 4);
        (await NumberOfAsync(s5.Id)).Should().Be(a + 1);

        // 3. 下移：把它移回 a+4 → 原 a+2..a+4 各 -1 補上前面的空號，回到初始狀態
        (await MoveAsync(s5.Id, a + 4)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await NumberOfAsync(s1.Id)).Should().Be(a);
        (await NumberOfAsync(s2.Id)).Should().Be(a + 1);
        (await NumberOfAsync(s3.Id)).Should().Be(a + 2);
        (await NumberOfAsync(s4.Id)).Should().Be(a + 3);
        (await NumberOfAsync(s5.Id)).Should().Be(a + 4);

        // 4. 同號 = no-op（不報錯、不動任何列）
        (await MoveAsync(s5.Id, a + 4)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await NumberOfAsync(s4.Id)).Should().Be(a + 3);
        (await NumberOfAsync(s5.Id)).Should().Be(a + 4);

        // 5. 他群組完全不受影響
        (await NumberOfAsync(other.Id)).Should().Be(otherNumber, because: "SignupType 不同 = 不同編號序列");

        // 6. 超出該群組現有範圍 → 400 VALIDATION_NUMBER_RANGE，且資料完全未動
        // sortDesc + pageSize=1 直接讓 DB 給出該群組的最大編號——搜尋分頁後不能再靠「取回整組再 Max」
        var groupResp = await client.GetAsync(
            $"/api/v1/signups?year={year}&ceremonyCategoryId={ceremonyId}&signupType={signupType}&sortDesc=true&pageSize=1");
        groupResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var group = (await groupResp.Content.ReadFromJsonAsync<SignupListResponse>())!;
        var groupMax = group.Items.Single().Number!.Value;

        var overResp = await MoveAsync(s5.Id, groupMax + 1);
        overResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await overResp.Content.ReadAsStringAsync()).Should().Contain("VALIDATION_NUMBER_RANGE");
        (await NumberOfAsync(s5.Id)).Should().Be(a + 4, because: "擋下時整筆交易 rollback");

        // 7. 目標 ≤ 0 → 400；未知 id → 404
        (await MoveAsync(s5.Id, 0)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await MoveAsync(Guid.NewGuid(), a + 1)).StatusCode.Should().Be(HttpStatusCode.NotFound);

        // 8. 移動不寫 SignupLog：被移動那筆仍只有「新增當下」那一筆歷程
        var logsResp = await client.GetAsync($"/api/v1/signups/{s5.Id}/logs");
        logsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await logsResp.Content.ReadFromJsonAsync<SignupLogListResponse>())!.Total
            .Should().Be(1, because: "移動與讓位都刻意不 append 歷程");
    }

    [Fact]
    public async Task Full_signup_lifecycle_create_read_and_logs()
    {
        var client = await AuthedAsync();

        // 1. 先建立一個臨時 Believer 給 signup 用
        var believerName = $"itest_b_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believerResp = await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            mailAddress = "整合測試地址",
        });
        believerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var believer = await believerResp.Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        try
        {
            // 2. POST /signups — 用一個未來年份 + 春季 + 普桌(4)，最不太可能撞到真實資料
            var futureYear = 999;
            var signupType = 4;  // 普 → NumberTitle "普"
            var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d"); // 春季
            var createReq = new
            {
                year = futureYear,
                ceremonyCategoryId = ceremonyId,
                signupType,
                believerId = believer!.Id,
                name = believerName,
                mailAddress = "整合測試地址",
                phone = "０９００－０００－０００",  // 全形 → 應轉半形
                fee = 1200,
                livingNames = new[] { "陽上一", "", "", "", "", "" },
                deadNames = new[] { "往生甲", "", "", "", "", "" },
            };
            var resp = await client.PostAsJsonAsync("/api/v1/signups", createReq);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await resp.Content.ReadFromJsonAsync<SignupListItem>();
            created.Should().NotBeNull();
            created!.Year.Should().Be(futureYear);
            created.SignupType.Should().Be(signupType);
            created.NumberTitle.Should().Be("普", because: "SignupType=4 → 普");
            created.Number.Should().BeGreaterThan(0);
            created.Phone.Should().Be("0900-000-000", because: "phone 應轉半形");

            var signupId = created.Id;

            // 3. GET /signups/{id}
            var getResp = await client.GetAsync($"/api/v1/signups/{signupId}");
            getResp.StatusCode.Should().Be(HttpStatusCode.OK);
            var got = await getResp.Content.ReadFromJsonAsync<SignupListItem>();
            got!.Name.Should().Be(believerName);

            // 4. GET /signups/{id}/logs — 應該有一筆 SignupLog
            var logsResp = await client.GetAsync($"/api/v1/signups/{signupId}/logs");
            logsResp.StatusCode.Should().Be(HttpStatusCode.OK);
            var logs = await logsResp.Content.ReadFromJsonAsync<SignupLogListResponse>();
            logs!.Total.Should().Be(1);
            logs.Items[0].SignupId.Should().Be(signupId);
            logs.Items[0].Number.Should().Be(created.Number);
            logs.Items[0].NumberTitle.Should().Be("普");
            logs.Items[0].Admin.Should().Be("Administrator", because: "backdoor JWT 的 name claim 是 Administrator");
            logs.Items[0].CeremonyCategoryTitle.Should().Be("春季");

            // 5. POST 第二筆相同 keepNumber → 應 409
            var dupResp = await client.PostAsJsonAsync("/api/v1/signups", new
            {
                year = futureYear,
                ceremonyCategoryId = ceremonyId,
                signupType,
                believerId = believer.Id,
                name = "another",
                mailAddress = "addr",
                keepNumber = true,
                customNumber = created.Number,
            });
            dupResp.StatusCode.Should().Be(HttpStatusCode.Conflict);
            var dupBody = await dupResp.Content.ReadAsStringAsync();
            dupBody.Should().Contain("SIGNUP_NUMBER_CONFLICT").And.Contain("編號重複");

            // 6. POST 第二筆 auto-number → 應拿到 number+1
            var nextResp = await client.PostAsJsonAsync("/api/v1/signups", new
            {
                year = futureYear,
                ceremonyCategoryId = ceremonyId,
                signupType,
                believerId = believer.Id,
                name = "another",
                mailAddress = "addr",
            });
            nextResp.StatusCode.Should().Be(HttpStatusCode.Created);
            var next = await nextResp.Content.ReadFromJsonAsync<SignupListItem>();
            next!.Number.Should().Be(created.Number + 1, because: "UPDLOCK 應該分配下一個編號");
        }
        finally
        {
            // Best-effort cleanup (硬刪除 Believer 會失敗如果還有 Signup，先不清；
            // futureYear=999 確保不影響真實資料)
        }
    }

    [Fact]
    public async Task Per_signup_override_columns_are_isolated_and_fallback_via_view()
    {
        // per-signup 覆寫（2026-07-21，方案 A）：報名自持堂號/員工類型/固定編號，
        // 改 A 不影響同信眾 B、也不回寫信眾主檔；未覆寫（null）的報名由 SignupView COALESCE 回退信眾值。
        var client = await AuthedAsync();

        var believerName = $"itest_ovr_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believerResp = await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,           // 非員工
            name = believerName,
            hallName = "原堂",
            mailAddress = "整合測試地址",
            isFixedNumber = false,
        });
        believerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var believer = await believerResp.Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 998;                                                     // 專用年份，避開真實資料
        const int signupType = 1;
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");      // 春季

        // 報名 A：覆寫三欄
        var aResp = await client.PostAsJsonAsync("/api/v1/signups", new
        {
            year, ceremonyCategoryId = ceremonyId, signupType, believerId = believer!.Id,
            name = believerName, mailAddress = "整合測試地址",
            hallName = "甲堂", employeeType = 2, isFixedNumber = true,
        });
        aResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var a = (await aResp.Content.ReadFromJsonAsync<SignupListItem>())!;

        // 報名 B：不送三欄 → 存 null → view COALESCE 回退信眾值
        var bResp = await client.PostAsJsonAsync("/api/v1/signups", new
        {
            year, ceremonyCategoryId = ceremonyId, signupType, believerId = believer.Id,
            name = believerName, mailAddress = "整合測試地址",
        });
        bResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var b = (await bResp.Content.ReadFromJsonAsync<SignupListItem>())!;

        // GET A → 覆寫值
        var aGet = (await (await client.GetAsync($"/api/v1/signups/{a.Id}")).Content.ReadFromJsonAsync<SignupListItem>())!;
        aGet.HallName.Should().Be("甲堂");
        aGet.EmployeeType.Should().Be(2);
        aGet.Employee.Should().Be("大殿", because: "Employee 字串由 COALESCE(S.EmployeeType,B.EmployeeType) 推導");
        aGet.IsFixedNumber.Should().BeTrue();

        // GET B → 回退信眾值（COALESCE）
        var bGet = (await (await client.GetAsync($"/api/v1/signups/{b.Id}")).Content.ReadFromJsonAsync<SignupListItem>())!;
        bGet.HallName.Should().Be("原堂");
        bGet.EmployeeType.Should().Be(1);
        bGet.IsFixedNumber.Should().BeFalse();

        // 改 A 未動信眾主檔
        var believerGet = (await (await client.GetAsync($"/api/v1/believers/{believer.Id}"))
            .Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>())!;
        believerGet.HallName.Should().Be("原堂", because: "報名覆寫不得回寫信眾主檔");
        believerGet.EmployeeType.Should().Be(1);
        believerGet.IsFixedNumber.Should().BeFalse();
    }

    [Fact]
    public async Task Clearing_hallName_and_addresses_actually_persists()
    {
        // 2026-07-31 客訴：既有的堂號／寄件地址／文牒地址要能整段刪掉（含城市與郵遞區號），存完不可長回來。
        // 兩個回歸點：
        //  (1) 堂號存空字串而非 null——存 null 會被 SignupView 的 COALESCE 補回信眾堂號。
        //  (2) 文牒地址／區號留空不再抄寄件段（舊 EditSignupForm.cs:255-267 的 fallback 已移除）。
        var client = await AuthedAsync();

        var cities = await (await client.GetAsync("/api/v1/zipcodes/cities"))
            .Content.ReadFromJsonAsync<Application.Zipcodes.ZipcodeCitiesResponse>();
        var city = cities!.Items.First();
        var areas = await (await client.GetAsync($"/api/v1/zipcodes?city={Uri.EscapeDataString(city)}"))
            .Content.ReadFromJsonAsync<Application.Zipcodes.ZipcodeAreasResponse>();
        var area = areas!.Items[0];

        var believerName = $"itest_clr_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believer = await (await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            hallName = "原堂",                 // 信眾有堂號 → 報名存 null 會被 COALESCE 撈回來
            mailAddress = "整合測試地址",
        })).Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 995;                                                    // 專用年份，避開真實資料
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");     // 春季

        var created = (await (await client.PostAsJsonAsync("/api/v1/signups", new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType = 1,
            believerId = believer!.Id,
            name = believerName,
            hallName = "甲堂",
            mailAddress = "整合測試地址",
            mailZipcodeId = area.ZipcodeId,
            textZipcodeId = area.ZipcodeId,
            textAddress = "整合測試文牒地址",
        })).Content.ReadFromJsonAsync<SignupListItem>())!;
        created.HallName.Should().Be("甲堂");

        // 全部清空（前端清欄位後送出的形狀：堂號/地址空字串、區號 null）
        var clearResp = await client.PutAsJsonAsync($"/api/v1/signups/{created.Id}", new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType = 1,
            believerId = believer.Id,
            name = believerName,
            customNumber = created.Number,
            hallName = "",
            mailAddress = "",
            mailZipcodeId = (int?)null,
            textAddress = "",
            textZipcodeId = (int?)null,
        });
        clearResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var cleared = (await (await client.GetAsync($"/api/v1/signups/{created.Id}"))
            .Content.ReadFromJsonAsync<SignupListItem>())!;
        cleared.HallName.Should().BeEmpty(because: "清空的堂號不得被 COALESCE 回退成信眾的「原堂」");
        cleared.MailAddress.Should().BeNullOrEmpty();
        cleared.MailCity.Should().BeNull(because: "城市/區域由 MailZipcodeID join 而來，區號清掉就整段消失");
        cleared.MailZone.Should().BeNull();
        cleared.MailZipcode.Should().BeNull();
        cleared.TextAddress.Should().BeNullOrEmpty(because: "文牒地址留空不得再抄寄件地址");
        cleared.TextCity.Should().BeNull();
        cleared.TextZone.Should().BeNull();
        cleared.TextZipcode.Should().BeNull();

        // 信眾主檔不受影響（per-signup 覆寫的既有保證）
        var believerGet = (await (await client.GetAsync($"/api/v1/believers/{believer.Id}"))
            .Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>())!;
        believerGet.HallName.Should().Be("原堂");
    }

    [Fact]
    public async Task Signup_zipcode_text_is_written_and_follows_area_changes()
    {
        // Signups 的郵遞區號有兩欄：MailZipcodeID（FK）與 MailZipcode（文字快照），SignupView 曝的是**文字欄**。
        // 早期只寫 FK → 新系統建立的報名，API 與收據郵寄封面的郵遞區號一律空白（2026-07-29 客訴）。
        // 寫入端改由 FK 現查文字，這裡鎖住「新增有值」與「改區域後跟著變」兩件事。
        var client = await AuthedAsync();

        // 取兩個不同區域（不寫死 ID：Zipcodes 是客戶資料，各環境可能不同）
        var cities = await (await client.GetAsync("/api/v1/zipcodes/cities"))
            .Content.ReadFromJsonAsync<Application.Zipcodes.ZipcodeCitiesResponse>();
        var city = cities!.Items.First();
        var areas = await (await client.GetAsync($"/api/v1/zipcodes?city={Uri.EscapeDataString(city)}"))
            .Content.ReadFromJsonAsync<Application.Zipcodes.ZipcodeAreasResponse>();
        areas!.Items.Count.Should().BeGreaterThan(1, because: "本測試需要兩個不同區域");
        var first = areas.Items[0];
        var second = areas.Items[1];

        var believerName = $"itest_zip_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var believer = await (await client.PostAsJsonAsync("/api/v1/believers", new
        {
            employeeType = 1,
            name = believerName,
            mailAddress = "整合測試地址",
        })).Content.ReadFromJsonAsync<Application.Believers.BelieverListItem>();

        const int year = 996;                                                    // 專用年份，避開真實資料
        var ceremonyId = Guid.Parse("18927907-dcad-42b2-8f2a-635c2e0fa98d");     // 春季

        var createResp = await client.PostAsJsonAsync("/api/v1/signups", new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType = 1,
            believerId = believer!.Id,
            name = believerName,
            mailAddress = "整合測試地址",
            mailZipcodeId = first.ZipcodeId,
            textZipcodeId = second.ZipcodeId,
            textAddress = "整合測試文牒地址",
        });
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = (await createResp.Content.ReadFromJsonAsync<SignupListItem>())!;
        created.MailZipcode.Should().Be(first.Zipcode, because: "新增時文字快照要跟著 FK 一起寫");
        created.TextZipcode.Should().Be(second.Zipcode);

        // 改區域（寄件換成 second）→ 文字快照要跟著換，不能留舊值
        var updateResp = await client.PutAsJsonAsync($"/api/v1/signups/{created.Id}", new
        {
            year,
            ceremonyCategoryId = ceremonyId,
            signupType = 1,
            believerId = believer.Id,
            name = believerName,
            mailAddress = "整合測試地址",
            customNumber = created.Number,
            mailZipcodeId = second.ZipcodeId,
            textZipcodeId = second.ZipcodeId,
            textAddress = "整合測試文牒地址",
        });
        updateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = (await (await client.GetAsync($"/api/v1/signups/{created.Id}"))
            .Content.ReadFromJsonAsync<SignupListItem>())!;
        updated.MailZipcode.Should().Be(second.Zipcode, because: "改區域後文字快照必須同步，否則印出舊號碼");
    }
}
