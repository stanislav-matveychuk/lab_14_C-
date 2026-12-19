using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz19.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quiztasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuizQuestion = table.Column<string>(type: "TEXT", nullable: false),
                    QuizAnswer = table.Column<string>(type: "TEXT", nullable: false),
                    Owner = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quiztasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Quiztasks",
                columns: new[] { "QuizQuestion", "QuizAnswer", "Owner" },
                values: new object[,]
                {
                    { "Скільки місяців мають хоча б 28 днів?", "Усі 12 місяців.", "Quiz19" },
                    { "Яке число наступне у послідовності 2, 4, 8, 16, якщо числа подвоюються?", "32.", "Quiz19" },
                    { "Що важче — кілограм заліза чи кілограм пуху?", "Вони важать однаково.", "Quiz19" },
                    { "Скільки кінців мають три з половиною палиці?", "Вісім. Половина палиці теж має два кінці.", "Quiz19" },
                    { "Що збільшується, коли з нього забирають землю?", "Яма.", "Quiz19" },
                    { "На столі лежало п’ять яблук. Ви взяли два. Скільки яблук у вас у руках?", "Два.", "Quiz19" },
                    { "Що належить вам, але інші вимовляють це частіше за вас?", "Ваше ім’я.", "Quiz19" },
                    { "У кімнаті чотири кути. У кожному сидить один кіт. Кожен бачить трьох інших. Скільки котів?", "Чотири.", "Quiz19" },
                    { "Яке найменше додатне число ділиться і на 4, і на 6 без остачі?", "12.", "Quiz19" },
                    { "Скільки разів можна відняти 10 саме від числа 100?", "Один раз. Потім залишиться 90.", "Quiz19" },
                    { "Що можна зламати, навіть не торкаючись?", "Обіцянку.", "Quiz19" },
                    { "Як розділити три яблука між трьома людьми, залишивши одне в кошику?", "Одній людині дати яблуко разом із кошиком.", "Quiz19" },
                    { "У двох сестер є спільний брат. Скільки всього дітей, якщо інших немає?", "Троє.", "Quiz19" },
                    { "Скільки розпилів потрібно, щоб поділити одну колоду на шість частин по черзі?", "П’ять.", "Quiz19" },
                    { "Електропоїзд їде на захід. Куди летить дим від двигуна?", "Електропоїзд не утворює диму.", "Quiz19" },
                    { "Який день буде через 10 днів після понеділка?", "Четвер. Після повного тижня залишається ще три дні.", "Quiz19" },
                    { "Два батьки і два сини з’їли три груші, кожен по одній. Як це можливо?", "Це дідусь, батько і син.", "Quiz19" },
                    { "Ви обігнали бігуна на другому місці. На якому місці ви тепер?", "На другому місці.", "Quiz19" },
                    { "Годинник б’є тричі за 4 секунди. За скільки секунд він проб’є шість разів?", "За 10 секунд. Між шістьма ударами є п’ять проміжків по 2 секунди.", "Quiz19" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Quiztasks");
        }
    }
}

