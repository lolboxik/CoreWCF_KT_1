using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using CoreWcfDemo.Server.Contracts;
using CoreWcfDemo.Server.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Регистрация служб CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();
builder.Services.AddTransient<Service>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });
});

builder.WebHost.UseNetTcp(808);

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<Service>(serviceOptions =>
    {
        serviceOptions.DebugBehavior.IncludeExceptionDetailInFaults = true;
        serviceOptions.BaseAddresses.Add(new Uri("http://localhost:5000"));
    });

    serviceBuilder.AddServiceEndpoint<Service, IService>(
        new BasicHttpBinding(BasicHttpSecurityMode.None),
        "Service.svc"   // итоговый адрес: http://localhost:5000/Service.svc
    );

    serviceBuilder.AddServiceEndpoint<Service, IService>(
        new NetTcpBinding
        {
            MaxReceivedMessageSize = 65536,
            Security = new NetTcpSecurity { Mode = SecurityMode.None }
        },
        "net.tcp://localhost:808/Service.svc/tcp"
    );

    var metadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    metadataBehavior.HttpGetEnabled = true;
});

app.Run();