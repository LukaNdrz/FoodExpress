using System.Globalization;
using System.Net;
using FoodExpress.Application.Services.Interfaces;
using FoodExpress.Domain.Interfaces;
using FoodExpress.Domain.Models.Entities;
using FoodExpress.Domain.Models.Enums;

namespace FoodExpress.Application.Services.Implementations
{
  public class EmailService : IEmailService
  {
    private const string Wine = "#2b0a12";
    private const string LightWine = "#5c2a35";
    private const string Ivory = "#f8efdf";
    private const string MutedText = "#cfb3ac";
    private const string Gold = "#ecb95a";

    // The pizza, row by row: P = pepperoni, b = basil leaf, o = olive.
    private static readonly string[] PizzaToppings = { "oPb", "PbPo", "boPbP", "PobP", "bPo" };

    private readonly IEmailRepository _emailRepository;

    public EmailService(IEmailRepository emailRepository)
    {
      _emailRepository = emailRepository;
    }

    public void SendOrderReceipt(User user, Order order)
    {
      _emailRepository.SendEmail(user.Email, $"FoodExpress - შეკვეთა {order.Id}", BuildReceiptHtml(user, order));
    }

    // Email clients ignore most modern CSS and often block images,
    // so the layout uses tables and inline styles, and the food is drawn with rounded shapes.
    public string BuildReceiptHtml(User user, Order order) => $"""
            <!DOCTYPE html>
            <html lang="ka">
            <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <meta name="color-scheme" content="dark">
            <title>FoodExpress</title>
            </head>
            <body style="margin:0;padding:0;background-color:{Wine};">
            <div style="display:none;max-height:0;overflow:hidden;">შეკვეთა {Encode(order.Id)}, სულ {Money(order.Total)}</div>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" bgcolor="{Wine}">
            <tr>
            <td align="center" style="padding:36px 24px 56px;">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:520px;font-family:Georgia,'Noto Serif Georgian',Sylfaen,serif;font-size:16px;line-height:1.5;color:{Ivory};">

            <tr>
            <td align="center" style="padding-bottom:36px;font-size:26px;color:{Gold};">FoodExpress</td>
            </tr>
            <tr>
            <td align="center">{BuildPicture(order)}</td>
            </tr>
            <tr>
            <td align="center" style="padding:40px 0 44px;">
            <h1 style="margin:0 0 16px;font-size:36px;line-height:1.25;font-weight:normal;color:{Ivory};">გემო, რომელისთვისაც<br>ღირს ლოდი</h1>
            <p style="margin:0;font-size:16px;color:{MutedText};">გამარჯობა, {Encode(user.Username)}! თქვენი შეკვეთა მივიღეთ.</p>
            </td>
            </tr>

            {BuildProgress(order.Status)}
            <tr>
            <td style="border-top:1px solid {Gold};">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
            {BuildItemRows(order)}
            </table>
            </td>
            </tr>

            <tr>
            <td style="padding:20px 0 0;">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
            {BuildSummaryRow("შუალედური ჯამი", Money(order.Subtotal), MutedText)}
            {BuildSummaryRow("მიწოდების საფასური", Money(order.DeliveryFee), MutedText)}
            {(order.Discount > 0 ? BuildSummaryRow("ფასდაკლება", "−" + Money(order.Discount), Gold) : "")}
            <tr>
            <td style="padding:20px 0 28px;font-size:20px;color:{Ivory};">სულ</td>
            <td align="right" style="padding:20px 0 28px;font-size:40px;line-height:1.1;white-space:nowrap;color:{Gold};">{Money(order.Total)}</td>
            </tr>
            </table>
            </td>
            </tr>

            <tr>
            <td style="border-top:1px solid {Gold};padding-top:24px;">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
            {BuildSummaryRow("შეკვეთა", "№ " + Encode(order.Id), Ivory)}
            {BuildSummaryRow("დრო", order.CreatedAt.ToString("dd.MM.yyyy, HH:mm", CultureInfo.InvariantCulture), Ivory)}
            {BuildSummaryRow("მისამართი", Encode(order.Address), Ivory)}
            </table>
            </td>
            </tr>
            <tr>
            <td align="center" style="padding-top:52px;font-size:24px;color:{Gold};">გემრიელად მიირთვით</td>
            </tr>

            </table>
            </td>
            </tr>
            </table>
            </body>
            </html>
            """;

    private static string BuildItemRows(Order order) => string.Concat(order.Items.Select(item => $"""
            <tr>
            <td style="padding:20px 16px 20px 0;border-bottom:1px solid {LightWine};">
            <div style="font-size:22px;line-height:1.35;color:{Ivory};">{Encode(item.Name)}</div>
            <div style="font-size:15px;color:{MutedText};">{item.Quantity} × {Money(item.UnitPrice)}</div>
            </td>
            <td align="right" style="padding:20px 0;border-bottom:1px solid {LightWine};font-size:20px;white-space:nowrap;color:{Ivory};">{Money(item.LineTotal)}</td>
            </tr>

            """));

    private static string BuildSummaryRow(string label, string value, string color) => $"""
            <tr>
            <td valign="top" style="padding:5px 16px 5px 0;color:{MutedText};">{label}</td>
            <td valign="top" align="right" style="padding:5px 0;color:{color};">{value}</td>
            </tr>
            """;

    // Five lines, one for each stage from Created to Delivered.
    private static string BuildProgress(OrderStatus status)
    {
      string[] stages = { "მიღებულია", "დადასტურებულია", "მზადდება", "გზაშია", "მიწოდებულია" };
      int current = (int)status;
      if (current >= stages.Length)
        return ""; // A cancelled order has no progress to show.

      string bars = string.Concat(stages.Select((_, i) =>
          $"""<td width="20%" style="padding:0 4px;"><div style="height:4px;line-height:4px;font-size:0;background-color:{(i <= current ? Gold : LightWine)};">&nbsp;</div></td>"""));
      string next = current < stages.Length - 1 ? $"შემდეგ: {stages[current + 1]}" : "";

      return $"""
                <tr>
                <td style="padding-bottom:44px;">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0"><tr>{bars}</tr></table>
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
                <tr>
                <td style="padding:12px 4px 0;color:{Gold};">{stages[current]}</td>
                <td align="right" style="padding:12px 4px 0;font-size:15px;color:{MutedText};">{next}</td>
                </tr>
                </table>
                </td>
                </tr>
                """;
    }

    // The picture matches the order: pizza first, then dessert, then drink.
    private static string BuildPicture(Order order)
    {
      bool Has(string type) => order.Items.Any(i => i.Type == type);

      if (Has(nameof(Pizza))) return BuildPizza();
      if (Has(nameof(Dessert))) return BuildCake();
      if (Has(nameof(Drink))) return BuildDrink();
      return BuildPizza();
    }

    // A slice of layer cake with a cherry, built from the top down.
    private static string BuildCake()
    {
      string cake =
          BuildBlock(30, 30, "border-radius:50%;background-color:#b5301c;") +
          BuildBlock(150, 20, "border-radius:10px 10px 0 0;background-color:#5a2a1c;") +
          BuildBlock(150, 28, "background-color:#c98a4b;") +
          BuildBlock(150, 14, "background-color:#fffaf0;") +
          BuildBlock(150, 28, "background-color:#c98a4b;") +
          BuildBlock(150, 14, "background-color:#fffaf0;") +
          BuildBlock(150, 28, "border-radius:0 0 4px 4px;background-color:#c98a4b;") +
          BuildBlock(214, 8, "border-radius:4px;background-color:#ecb95a;") +
          BuildBlock(16, 24, "background-color:#ecb95a;") +
          BuildBlock(84, 8, "border-radius:4px;background-color:#ecb95a;");
      return BuildCircle(290, Ivory, 42, "", cake);
    }

    // A glass of lemonade with a straw, ice and a slice of lemon.
    private static string BuildDrink()
    {
      string lemon = BuildCircle(52, "#e8a317", 4, "", BuildCircle(44, "#fff6cf", 4, "", BuildCircle(36, "#f9d648", 0, "", "")));
      string ice = BuildBlock(30, 30, "display:inline-block;margin:0 4px;border-radius:7px;background-color:#fdf0b8;");
      string lemonade = BuildBlock(102, 136, "padding-top:14px;border-radius:0 0 19px 19px;background-color:#f5c75f;",
          ice + ice + BuildBlock(52, 60, "padding-top:14px;", lemon));
      string glass = BuildBlock(112, 160, "border:5px solid #a9bfc4;border-top:0;border-radius:0 0 24px 24px;background-color:#e3ecec;",
          BuildBlock(1, 19, "") + lemonade);
      string straw = BuildBlock(9, 40, "margin-left:122px;background-color:#b5301c;");
      return BuildCircle(290, Ivory, 40, "", straw + glass);
    }

    private static string BuildBlock(int width, int height, string style, string content = "") =>
        $"""<div style="box-sizing:border-box;width:{width}px;height:{height}px;margin:0 auto;font-size:0;{style}">{content}</div>""";

    // Circles inside circles: plate, plate rim, crust, sauce, cheese. The toppings lie on the cheese.
    private static string BuildPizza()
    {
      string toppings = string.Concat(PizzaToppings.Select(row =>
          $"""<div style="height:35px;line-height:35px;white-space:nowrap;">{string.Concat(row.Select(BuildTopping))}</div>"""));

      string pizza = BuildCircle(182, "#f5c75f", 0, "", toppings);
      pizza = BuildCircle(194, "#b5301c", 6, "", pizza);
      pizza = BuildCircle(222, "#d38a3c", 11, "border:3px solid #b06a28;", pizza);
      pizza = BuildCircle(252, "#fffaf0", 14, "border:1px solid #dccbb0;", pizza);
      return BuildCircle(290, Ivory, 18, "", pizza);
    }

    private static string BuildCircle(int size, string color, int padding, string border, string content) =>
        $"""<div style="box-sizing:border-box;width:{size}px;height:{size}px;padding:{padding}px;{border}border-radius:50%;background-color:{color};margin:0 auto;text-align:center;font-size:0;">{content}</div>""";

    private static string BuildTopping(char topping)
    {
      string shape = topping switch
      {
        'P' => "width:30px;height:30px;border:2px solid #8f1f16;border-radius:50%;background-color:#c43a26;",
        'b' => "width:24px;height:16px;margin:0 3px;border-radius:0 100% 0 100%;background-color:#3f7a35;",
        _ => "width:6px;height:6px;margin:0 4px;border:4px solid #2c2630;border-radius:50%;background-color:#f5c75f;"
      };
      return $"""<span style="display:inline-block;box-sizing:content-box;vertical-align:middle;{shape}"></span>""";
    }

    private static string Money(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture) + " ₾";

    // Names and addresses are typed by users, so they must not be able to inject HTML.
    private static string Encode(string value) => WebUtility.HtmlEncode(value);
  }
}
