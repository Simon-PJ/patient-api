# Patient API

## Enterprise considerations

### Patient ID

My assumption is the patient ID is an int because it would directly map to an auto incrementing primay key in the database. If we expose an int to the outside world via the get method however, it can be quite easy to guess and get records for patients. This is less of a problem if the service is internal facing only and sits within a private network.

TODO:
- handle network errors with database
- describe auth considerations
- talk about database options