using System.Collections.Generic;
using System.Linq;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Grosu_Andrada_gRPCService;

namespace Grosu_Andrada_gRPCService.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly ILogger<GreeterService> _logger;

        public GreeterService(ILogger<GreeterService> logger)
        {
            _logger = logger;
        }

        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            _logger.LogInformation("The message is received from {Name}", request.Name);

            return Task.FromResult(new HelloReply
            {
                Message = "Hello " + request.Name
            });
        }

        public override Task<SResponse> SendStatus(SRequest request, ServerCallContext context)
        {
            List<StatusInfo> statusList = StatusRepo();
            SResponse sRes = new SResponse();
            sRes.StatusInfo.AddRange(statusList.Skip(request.No - 1).Take(1));
            return Task.FromResult(sRes);
        }

        private List<StatusInfo> StatusRepo()
        {
            return new List<StatusInfo> {
                new StatusInfo { Author = "Randy",  Description = "Task 1 in progess"},
                new StatusInfo { Author = "John",   Description = "Task 1 just started"},
                new StatusInfo { Author = "Miriam", Description = "Finished all tasks"},
                new StatusInfo { Author = "Steve",  Description = "Task 2 in progress"}
            };
        }

        public override async Task SendStatusSS(SRequest request, IServerStreamWriter<SResponse> responseStream, ServerCallContext context)
        {
            List<StatusInfo> statusList = StatusRepo();
            SResponse sRes;
            var i = 0;
            while (!context.CancellationToken.IsCancellationRequested && i < statusList.Count)
            {
                sRes = new SResponse();
                sRes.StatusInfo.Add(statusList[i]);
                await responseStream.WriteAsync(sRes);
                i++;

                await Task.Delay(1000);
            }
        }

        public override async Task<SResponse> SendStatusCS(IAsyncStreamReader<SRequest> requestStream, ServerCallContext context)
        {
            List<StatusInfo> statusList = StatusRepo();
            SResponse sRes = new SResponse();
            await foreach (var message in requestStream.ReadAllAsync())
            {
                var index = message.No - 1;   

                if (index >= 0 && index < statusList.Count)
                {
                    sRes.StatusInfo.Add(statusList[index]);
                }
               
            }
            return sRes;
        }

        public override async Task SendStatusBD  (IAsyncStreamReader<SRequest> requestStream,IServerStreamWriter<SResponse> responseStream,ServerCallContext context)
        {
            List<StatusInfo> statusList = StatusRepo();

            await foreach (var message in requestStream.ReadAllAsync())
            {
                var index = message.No - 1;   

                if (index >= 0 && index < statusList.Count)
                {
                    var sRes = new SResponse();
                    sRes.StatusInfo.Add(statusList[index]);
                    await responseStream.WriteAsync(sRes);
                }
               
            }
        }

    }
}
