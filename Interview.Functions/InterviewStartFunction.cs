using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;

namespace Interview.Functions
{
    public class InterviewStartFunction
    {
        private readonly ILogger _logger;

        public InterviewStartFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<InterviewStartFunction>();
        }

        [Function("InterviewStart")]
        public HttpResponseData Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "interview/start")]
        HttpRequestData req)
        {
            var session = SessionStore.Create();

            var message = new ChatMessage
            {
                Role = "ai",
                Type = "text",
                Content = "Welcome! Let’s begin the interview.\n\nExplain dependency injection in .NET.",
                Timestamp = DateTime.UtcNow
            };

            session.Messages.Add(message);

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.WriteAsJsonAsync(new
            {
                session.SessionId,
                Message = message
            });

            return response;
        }
    }
}
