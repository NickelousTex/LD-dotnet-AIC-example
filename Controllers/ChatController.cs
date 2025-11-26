using Microsoft.AspNetCore.Mvc;
using LaunchDarkly.Sdk;
using LaunchDarkly.Sdk.Server;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class ChatController : ControllerBase
{
    private readonly LdClient ldclient;
    private readonly Context ldcontext;

    public ChatController()
    {
        ldclient = LDClient.Client;

        Context userContext = Context.Builder("user-018e7bd4-ab96-782e-87b0-b1e32082b481")
            .Kind("user")
            .Name("Miriam Wilson")
            .Set("language", "en")
            .Set("tier", "premium")
            .Set("userId", "mwilson")
            .Set("role", "developer")
            .Set("email", "miriam.wilson@example.com")
            .Build();
        Context devContext = Context.Builder("device-018e7bd4-ab96-782e-87b0-b1e32082b481")
            .Kind("device")
            .Set("os", "macOS")
            .Set("osVersion", "15.6")
            .Set("model", "MacBook Pro")
            .Set("manufacturer", "Apple")
            .Build();
        ldcontext = Context.MultiBuilder()
            .Add(userContext)
            .Add(devContext)
            .Build();
    }

    [HttpPost]
    public ActionResult<ChatResponse> Post([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Message))
        {
            return BadRequest(new ChatResponse { Response = "Please provide a message." });
        }

        var message = request.Message.ToLower().Trim();
        var response = GenerateResponse(message);

        return Ok(new ChatResponse { Response = response });
    }

    private string GenerateResponse(string message)
    {
        // Simple rule-based chatbot - can be enhanced with LaunchDarkly AI Config
        if (message.Contains("hello") || message.Contains("hi") || message.Contains("hey"))
        {
            return "Hello! I'm here to help you with your coffee supply needs. What can I assist you with today?";
        }

        if (message.Contains("product") || message.Contains("item") || message.Contains("sell"))
        {
            return "We offer a wide range of coffee supplies including beans, cups, grinders, espresso machines, syrups, and more! Check out our Products page to see everything we have available.";
        }

        if (message.Contains("price") || message.Contains("cost") || message.Contains("expensive"))
        {
            return "Our pricing varies by product and quantity. For wholesale pricing information, please contact us at hello@coffeesupply.example or call (555) 123-4567. We offer competitive rates for bulk orders!";
        }

        if (message.Contains("order") || message.Contains("purchase") || message.Contains("buy"))
        {
            return "To place an order, please visit our Contact page or reach out directly at hello@coffeesupply.example. Our team will help you with pricing and delivery options.";
        }

        if (message.Contains("delivery") || message.Contains("shipping") || message.Contains("ship"))
        {
            return "We offer delivery services for all our products. Delivery times and costs depend on your location and order size. Contact us for specific delivery information!";
        }

        if (message.Contains("hours") || message.Contains("open") || message.Contains("time"))
        {
            return "Our business hours are Monday through Friday 8:00 AM to 6:00 PM, and Saturday 9:00 AM to 1:00 PM. We're closed on Sundays.";
        }

        if (message.Contains("contact") || message.Contains("phone") || message.Contains("email"))
        {
            return "You can reach us at hello@coffeesupply.example or call us at (555) 123-4567. We're happy to help with any questions!";
        }

        if (message.Contains("coffee") || message.Contains("bean") || message.Contains("roast"))
        {
            return "We source high-quality coffee beans from around the world. We offer various roast levels and can help you find the perfect beans for your café. Would you like to know more about our selection?";
        }

        if (message.Contains("thank") || message.Contains("thanks"))
        {
            return "You're welcome! Is there anything else I can help you with?";
        }

        if (message.Contains("bye") || message.Contains("goodbye") || message.Contains("see you"))
        {
            return "Thank you for contacting Coffee Supply Co. Have a great day!";
        }

        // Default response
        return "I'm here to help with questions about our coffee supplies, products, pricing, orders, and delivery. What would you like to know?";
    }
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatMessage>? History { get; set; }
}

public class ChatMessage
{
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

public class ChatResponse
{
    public string Response { get; set; } = string.Empty;
}

