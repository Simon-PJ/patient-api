# Patient API

## Using the API

### Postman collection

A postman collection has been included in the root of the repo. It has a single call to test the GetPatient endpoint.

## Further testing

I like to include some integration/end to end tests for my applications. For an API like this, it would likely be running the endpoint, calling it through http/s like a real consumer, and using a real database (or as close to the real thing as possible). I'd include less cases for these kind of tests, but they do give a lot of confidence that the system is working as intended.

## Enterprise considerations

### Patient ID

My assumption is the patient ID is an int because it would directly map to an auto incrementing primay key in the database. However, if we expose an int to the outside world via the get method, it can be quite easy to guess and get records for patients. This is less of a problem if the service is internal facing only and sits within a private network.

### Database

In an enterprise system we may be bound to an existing database schema. e.g. its common for older systems to have a large SQL database which houses _everything_. If this was a new service, we might instead look to have its own datastore. As it stands, we basically have a key/value situation. We want to be able to find patient records, given a patient id. In this scenario a nosql key/value database such as DynamoDB or Azure Cosmos could be a good fit.

### Authentication & Authorisation

If this service is internal facing only, and we call it from services only within the internal network then we might get away without any auth or something simple like an API key. However, if we go outside this boundary we certainly something more robust.

A likely option is to use JWTs. Web API gives us in built functionality to handle them. We would need to select a suitable identity provider to supply tokens. In AWS I would look at Cognito - Azure will likely have an equivalent.

### Cache

A cache would be a good idea in an enterprise solution in order to:
1. Increase perfomance by making less database calls (slower) and more cache calls (fast)
2. Potentially save money in a cloud environment by making less billable db calls

In the solution I have used a memory cache. Depending on the traffic our service sees this cache might take up a lot of memory. In an enterprise system we will probably want to offload it from the service into an external cache. Redis is commonly used and cloud providers offer managed options.

We would need to do an investigation as to optimal time to live for the cache. For the data we currently have, my assumption would be that it would rarely change. GP practice will _occasionally_ change and name might also on occasion (marriage etc.). Therefore I would guess that we can retain results in cache for a long period of time.

### Data Concerns

We are exposing quite a lot of personal data via the endpoint. I would question whether we need to return all of it together. The answer may be yes: it may be that the use case for this endpoint is to populate the personal details page of an NHS app, but equally the answer may be no. Maybe NHS Number and Name are needed at the same time, but DOB is never needed for that call. In that case, it would be better to add extra endpoints to only expose what is needed at the time.

### Observability

As it stands, there are a few logs in the API. In an enterprise system we would want to expand on that. We could add traces and metrics to give different insights as to what is going on. We could potentially decrease the number of logs we hold off the back of this, saving space and money depending on our obserbility solution. We could look to an observability platform to give us nice ways to view these things, create dashboards, and setup alerts. Grafana would be a common choice.

### Rate limiting

We may want to guard against consumers making too many requests too fast. This may be to stop a consumer using more than their fair share of the service resources and impacting performance for other consumers, or it may be to guard against malicious requests. We can configure web api to perform rate limiting, or we could handle it outside the API via a load balancer, for example.

### Scaling

There may come a time where our current solution does not handle the amount of traffic our service is receiving. If that happened there are a few ways we can scale depending on the bottle neck. Some examples might be:

- If the service is hitting CPU/memory limits, we might look to deploying replicas. We could put a load balance in front of these instances and to start and direct traffic evenly.
- The database might be the bottleneck. If using a SQL database for example and we have a single instance, all reads and writes would be hitting the same database. We could introduce some read replicas to separate reads and writes. Having multiple read replicas would distribute the read load better.