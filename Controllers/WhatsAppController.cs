using Microsoft.AspNetCore.Mvc;
using Twilio.TwiML;

namespace WhatsAppDemo.Controllers
{
    [ApiController]
    [Route("api/whatsapp")]
    public class WhatsAppController : Controller
    {


        [HttpPost]
        public IActionResult ReceiveMessage()
        {
            var msg = Request.Form["Body"].ToString().ToLower();

            string reply = "";

            if (msg == "hi")
            {
                reply = "Welcome to  WhatsApp Business OS\n\n" +
                        "1 - Today Sales\n" +
                        "2 - Outstanding\n" +
                        "3 - Stock";
            }
            else if (msg == "1")
            {
                reply = "📊 Today Sales\nBilling ₹2,45,300\nOrders 17\nCollection ₹85,000";
            }
            else if (msg == "2")
            {
                reply = "💰 Outstanding\nMihir Medical ₹45,000\nPatel Pharma ₹18,000";
            }
            else if (msg == "3")
            {
                reply = "📦 Stock\nDolo 650 - 165\nParacetamol - 240";
            }
            else
            {
                reply = "Type 'hi' to start";
            }

            var response = new MessagingResponse();
            response.Message(reply);

            return Content(response.ToString(), "text/xml");
        }

    }
}
