var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var db = sql.AddDatabase("drycleaning");

var kafka = builder.AddKafka("drycleaning-kafka")
    .WithKafkaUI();

var kafkaTopic = builder.AddParameter("KafkaTopic");
var kafkaConsumerGroup = builder.AddParameter("KafkaConsumerGroup");
var batchSize = builder.AddParameter("GeneratorBatchSize");
var payloadLimit = builder.AddParameter("GeneratorPayloadLimit");
var waitTime = builder.AddParameter("GeneratorWaitTime");

builder.AddProject<Projects.DryCleaning_Generator>("generator")
    .WithEnvironment("Kafka__TopicName", kafkaTopic)
    .WithEnvironment("Generator__BatchSize", batchSize)
    .WithEnvironment("Generator__PayloadLimit", payloadLimit)
    .WithEnvironment("Generator__WaitTime", waitTime)
    .WithReference(kafka)
    .WaitFor(kafka);

// Адреса API и клиента фиксированы: клиент работает в браузере, не видит переменных окружения Aspire
// и берёт адрес API из своего wwwroot/appsettings.json
var api = builder.AddProject<Projects.DryCleaning_Api>("api", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithEnvironment("Kafka__TopicName", kafkaTopic)
    .WithEnvironment("Kafka__ConsumerGroup", kafkaConsumerGroup)
    .WithReference(db)
    .WithReference(kafka)
    .WaitFor(db)
    .WaitFor(kafka)
    .WithHttpHealthCheck("/health", endpointName: "https");

var client = builder.AddProject<Projects.DryCleaning_Client>("client", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    // API разрешает запросы только с https-адреса клиента, поэтому ссылку http в списке ресурсов не показываем
    .WithUrlForEndpoint("http", url => url.DisplayLocation = UrlDisplayLocation.DetailsOnly);

// По этому адресу API разрешает запросы из браузера (CORS)
api.WithEnvironment("Client__Origin", client.GetEndpoint("https"));

builder.Build().Run();