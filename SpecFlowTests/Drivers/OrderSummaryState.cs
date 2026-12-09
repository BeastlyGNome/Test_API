using Microsoft.AspNetCore.Mvc;
using TestApi.Models;

namespace SpecFlowTests.Drivers
{
    public class OrderSummaryState
    {
        public ActionResult<Response> ActionResult { get; set; }
    }
}