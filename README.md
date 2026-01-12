# Digital Notes Manager

ãáÎÕ ÇáãÔÑæÚ

Digital Notes Manager åæ ÊØÈíŞ ÓØÍ ãßÊÈ (Windows Forms) áÅÏÇÑÉ ÇáãáÇÍÙÇÊ ÇáÔÎÕíÉ: ÅäÔÇÁ¡ ÊÚÏíá¡ ÊäÙíã æÍİÙ ÇáãáÇÍÙÇÊ. ÇáãÔÑæÚ ãÈäí Úáì .NET 9 æíÓÊÎÏã Entity Framework Core ãÚ SQL Server ááÈíÇäÇÊ¡ ßãÇ íÓÊİíÏ ãä Dependency Injection ÚÈÑ Generic Host áÊßæíä ÇáÎÏãÇÊ æÇáÜ DbContext.

ÇáÃåÏÇİ æÇáæÙÇÆİ ÇáÃÓÇÓíÉ

- ÊÓÌíá ÏÎæá æÊÓÌíá ãÓÊÎÏãíä.
- ÅäÔÇÁ æÊÍÑíÑ æÍĞİ ÇáãáÇÍÙÇÊ.
- ÊäÙíã ÇáãáÇÍÙÇÊ Öãä "İÆÇÊ" (Categories).
- ÏÚã ÍİÙ/İÊÍ ÇáãáİÇÊ ÈÕíÛ äÕíÉ æRTF.
- ÏÚã ÊĞßíÑÇÊ (Reminder) æÚÑÖ ÅÔÚÇÑÇÊ ÈÓíØÉ.
- æÇÌåÉ ãÊÚÏÏÉ ÇáäæÇİĞ (MDI) ááæÕæá Åáì ÚÏÉ ãáÇÍÙÇÊ İí äİÓ ÇáæŞÊ.

ÇáãáİÇÊ æÇáãÌáÏÇÊ ÇáãåãÉ

- `DigitalNotesManager.csproj` — ãáİ ÇáãÔÑæÚ (WinForms¡ net9.0-windows).
- `appsettings.json` — ÅÚÏÇÏÇÊ ÇáÊØÈíŞ¡ ÓáÓáÉ ÇáÇÊÕÇá ÈŞÇÚÏÉ ÇáÈíÇäÇÊ.
- `Context/MyContext.cs` — ÊÚÑíİ `DbContext` ááßíÇäÇÊ: `Users`, `Notes`, `Categories`¡ æÅÚÏÇÏ ÇÊÕÇá SQL Server.
- `Context/MyContextFactory.cs` — ãÕäÚ Òãä ÇáÊÕãíã `IDesignTimeDbContextFactory<MyContext>` áÇÒÏæÇÌíÉ ÃÏæÇÊ EF.
- `Model/` or `Login.Model` æ `NoteEditor.Models` — ÍíË ÊæÌÏ ÇáßíÇäÇÊ (äãÇĞÌ ÇáÈíÇäÇÊ):
  - `Note` — ÊãËíá ÇáãáÇÍÙÉ ãÚ ÎÕÇÆÕ ãËá Title, Content, Category, CreationDate, ReminderDate, UserID.
  - `User` — ÊãËíá ÇáãÓÊÎÏã ãÚ Username æ Password æ ÚáÇŞÉ One-to-Many ãÚ Note.
  - `Category` — ÊãËíá ÇáİÆÉ ãÚ CategoryId æCategoryName.
- `Forms/` æãáİÇÊ ÇáæÇÌåÉ ÇáÑÆíÓíÉ:
  - `LoginForm.cs` — æÇÌåÉ ÇáÏÎæá.
  - `RegisterForm.cs` — æÇÌåÉ ÊÓÌíá ÇáãÓÊÎÏã.
  - `MainForm.cs` — ÇáæÇÌåÉ ÇáÑÆíÓíÉ (MDI): íÚÑÖ ÇáŞæÇÆã¡ ÇáÈØÇŞÇÊ¡ æÅÏÇÑÉ ÇáãáÇÍÙÇÊ.
  - `Form1.cs` — ãÍÑøÑ/ãäÔÆ ÇáãáÇÍÙÇÊ.
  - `Categoryform.cs`, `AddCategory.cs`, `CategorySelector.cs` — ÅÏÇÑÉ ÇáİÆÇÊ.
  - `NoteCard.cs` — ãßæøä ÚÑÖ ÇáÈØÇŞÉ áßá ãáÇÍÙÉ.
  - `viewNote.cs` — äÇİĞÉ ÚÑÖ ãáÇÍÙÉ.
- `tools/SeedRunner/` — ãÔÑæÚ ÃÏÇÉ ãÓÇÚÏÉ áÊÔÛíá ÈíÇäÇÊ ÇÈÊÏÇÆíÉ (Seed). íõİÖá ÊÔÛíáå ßãÔÑæÚ ãäİÕá.

Êßæíä ÇáÇÊÕÇá ÈŞÇÚÏÉ ÇáÈíÇäÇÊ

- `appsettings.json` íÍÊæí ÇáÂä Úáì:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=DigitalNotesDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": { ... }
}

ãáÇÍÙÉ: ÃËäÇÁ ÇáÊØæíÑ Êã ÅÖÇİÉ `TrustServerCertificate=True` áÊÌÇæÒ ÃÎØÇÁ ÇáÔåÇÏÉ ÚäÏ ÇáÇÊÕÇá ÈÎÇÏã ãÍáí. ÈÏíá Âãä ááÊØæíÑ: ÇÓÊÎÏã LocalDB `Server=(localdb)\\MSSQLLocalDB;`.

ÊåíÆÉ `MyContext` æDI

- `Context/MyContext.cs` íÏÚã ËáÇËÉ ÓíäÇÑíæåÇÊ ÅäÔÇÁ:
  - ßæäÓÊÑßÊæÑ ÈÏæä æÓÇÆØ (áÊæáÒ Ãæ ÃæŞÇÊ ÎÇÕÉ).
  - ßæäÓÊÑßÊæÑ íŞÈá `DbContextOptions<MyContext>` (áÜ DI ÚÈÑ Host).
  - ßæäÓÊÑßÊæÑ íŞÈá `IConfiguration`¡ æíŞÑÃ ÓáÓáÉ ÇáÇÊÕÇá ÏÇÎá `OnConfiguring` ÅĞÇ áã Êßä ÇáÎíÇÑÇÊ ãõÍÏÏÉ.
- `Program.cs`:
  - íÈäí `IConfiguration` ãä `appsettings.json`.
  - íäÔÆ Host ÚÈÑ `Host.CreateDefaultBuilder()` æíÓÌá `MyContext` ÈÇÓÊÎÏÇã `services.AddDbContext<MyContext>(...)`.
  - íäİøĞ `ctx.Database.Migrate()` ÚäÏ ÇáÅŞáÇÚ áÊØÈíŞ ÇáãåÇÌÑÇÊ ÊáŞÇÆíÇğ.

ÃÏæÇÊ EF Core Òãä ÇáÊÕãíã

- ÃÖİäÇ `Context/MyContextFactory.cs` (IDesignTimeDbContextFactory) áÊÌäÈ ÛãæÖ ãõäÔÆí `MyContext` ÚäÏ ÊÔÛíá ÃæÇãÑ `dotnet ef` Òãä ÇáÊÕãíã.
- ÊæÕíÊí: ÇÓÊÎÏã ÏÇÆãğÇ `IDesignTimeDbContextFactory` ÚäÏãÇ íßæä áÏì DbContext ÚÏÉ ßæäÓÊÑßÊÑÇÊ áÊÓåíá Úãá ÃÏæÇÊ EF.

ßíİíÉ ÅäÔÇÁ æÊØÈíŞ ÇáãåÇÌÑÇÊ (Migrations)

1. ÊÍŞŞ ãä ÊËÈíÊ `dotnet-ef`:
   - `dotnet tool list --global` íÌÈ Ãä íÚÑÖ `dotnet-ef`.
2. ÅäÔÇÁ ãåÇÌÑÉ ÌÏíÏÉ:
   - `dotnet ef migrations add InitialFullCreate --project DigitalNotesManager.csproj --startup-project DigitalNotesManager.csproj`
3. ÊØÈíŞ ÇáãåÇÌÑÇÊ Úáì ŞÇÚÏÉ ÇáÈíÇäÇÊ:
   - `dotnet ef database update --project DigitalNotesManager.csproj --startup-project DigitalNotesManager.csproj`
4. ÅĞÇ ÃÑÏÊ ÅÚÇÏÉ ÈäÇÁ ÇáŞÇÚÏÉ (ÊÌÑíÈí):
   - `dotnet ef database drop --project DigitalNotesManager.csproj --startup-project DigitalNotesManager.csproj --force`

ÇáãÔßáÇÊ ÇáÊí æÇÌåäÇåÇ æÇáÍáæá

- Ambiguous constructors: ÈÓÈÈ æÌæÏ ÚÏÉ ßæäÓÊÑßÊÑÇÊ İí `MyContext`¡ ÃÏæÇÊ EF ÃÈáÛÊ Úä ÛãæÖ. ÇáÍá: ÃäÔÃäÇ `MyContextFactory` áÒãä ÇáÊÕãíã.
- ÎØÃ SSL/ÔåÇÏÉ ÚäÏ ÇáÇÊÕÇá ãÚ `Server=.`: Íõáøó ãÄŞÊğÇ ÚÈÑ `TrustServerCertificate=True` İí ÓáÓáÉ ÇáÇÊÕÇá. ááãÍíØ ÇáÅäÊÇÌí¡ ËÈÊ ÔåÇÏÉ ãæËæŞÉ Ãæ ÇÓÊÎÏã ÇÊÕÇá ãÔİøÑ ÕÍíÍ.
- ÊßÑÇÑ ÌÏÇæá ÚäÏ ãÍÇæáÉ ÊØÈíŞ ãåÇÌÑÇÊ Úáì ŞÇÚÏÉ ãæÌæÏÉ: Êã ÍáåÇ ÈÍĞİ ÇáŞÇÚÏÉ Ëã ÅÚÇÏÉ ÊØÈíŞ ÇáãåÇÌÑÇÊ (`database drop` Ëã `database update`).

ÊÍĞíÑÇÊ İí ÇáãÔÑæÚ

- Nullable reference warnings: ÇáÚÏíÏ ãä ÇáÎÕÇÆÕ/events/ÍŞæá ÛíÑ ãõåíÃÉ. íæÕì ÈãÑÇÌÚÊåÇ æÅÖÇİÉ `string?` Ãæ `required` Ãæ ÊåíÆÉ ÇáŞíã áÊŞáíá ÊÍĞíÑÇÊ ÇáÜcompiler.
- ßáãÇÊ ÇáãÑæÑ ãÎÒäÉ ßäÕ æÇÖÍ: íÌÈ ÇÓÊÈÏÇá Ğáß ÈÊÌÒÆÉ ÂãäÉ (PBKDF2, bcrypt, Argon2) ŞÈá Ãí äÔÑ.

ÊÍÓíäÇÊ ãŞÊÑÍÉ

- ÇÓÊÎÏÇã ÑãÒ ãÑæÑ ãÔİÑ ÈÏáÇğ ãä ÊÎÒíä ÇáäÕ ÇáæÇÖÍ.
- ÏãÌ ÊÓÌíá ãÑßÒí (Serilog) áÊÓÌíá ÃÎØÇÁ ÇáÊØÈíŞ æåÌÑÉ ÇáŞÇÚÏÉ.
- äŞá ßá ÇáäãÇĞÌ (Models) Åáì ãÔÑæÚ æÇÍÏ/ÇÓã ãÓÇÍÉ æÇÖÍÉ (`Login.Model` Ãæ `NoteEditor.Models`) áÊŞáíá ÇáÇÑÊÈÇß.
- İÕá ØÈŞÉ ÇáÈíÇäÇÊ İí ãÔÑæÚ Class Library ãäİÕá (ãËáÇğ `DigitalNotesManager.Data`) áÊÍÓíä ÇáÇÎÊÈÇÑ æÅÚÇÏÉ ÇáÇÓÊÎÏÇã.
- ÅÖÇİÉ ÇÎÊÈÇÑÇÊ (Unit/Integration) ÎÇÕÉ ÈØÈŞÉ ÇáÈíÇäÇÊ.

ÇáÊÍŞŞ ÇáíÏæí ãä ÇáÌÏÇæá

- ÈÚÏ `database update`¡ ÇİÊÍ SQL Server Management Studio Ãæ Azure Data Studio¡ æÇÊÕá ÈÇáãÎÏã:
  - ÇÈÍË Úä ŞÇÚÏÉ `DigitalNotesDb` Ëã ÇáÌÏÇæá: `Users`, `Notes`, `Categories`.
  - ÊÍŞŞ ãä ÇáãİÇÊíÍ æÇáİåÇÑÓ æÇáŞíæÏ.

ÃæÇãÑ ãİíÏÉ ÓÑíÚÉ

- `dotnet restore`
- `dotnet build`
- `dotnet ef migrations list --project DigitalNotesManager.csproj --startup-project DigitalNotesManager.csproj`
- `dotnet ef database update --project DigitalNotesManager.csproj --startup-project DigitalNotesManager.csproj`

ÎÇÊãÉ

ÇáãÔÑæÚ ÌÇåÒ ááÊÔÛíá ãÍáíğÇ ÈÚÏ ÖÈØ ÓáÓáÉ ÇáÇÊÕÇá. Êã ÅÚÏÇÏ EF Core æãåÇÌÑÇÊå æÊæİÑÊ ÂáíÇÊ Òãä ÇáÊÕãíã. åäÇß ÈÚÖ ÇáÊÍÓíäÇÊ ÇáÃãäíÉ æÇáÊäÙíãíÉ ÇáãæÕì ÈåÇ ŞÈá ÇáÇÓÊÎÏÇã İí ÈíÆÉ ÅäÊÇÌíÉ.

ÅĞÇ ÊæÏ¡ ÃÓÊØíÚ ÇáÂä:
- ÅÖÇİÉ ãËÇá ÇÓÊÚáÇã SQL ááÊÍŞŞ ãä ÇáåíÇßá¡
- ÅÕáÇÍ ÊÍĞíÑÇÊ nullable ÊáŞÇÆíğÇ Ãæ ÇŞÊÑÇÍ ÊÛííÑÇÊ¡
- İÕá ØÈŞÉ ÇáÈíÇäÇÊ Åáì ãÔÑæÚ ãÓÊŞá Ãæ ÅÚÇÏÉ ÊÓãíÉ ÇáãÓÇÍÇÊ ÇáÇÓã (namespaces).
