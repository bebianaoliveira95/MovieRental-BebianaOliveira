# MovieRental Exercise

This is a dummy representation of a movie rental system.
Can you help us fix some issues and implement missing features?

 * The app is throwing an error when we start, please help us. Also, tell us what caused the issue.
 * **R:** The application was registering IRentalFeatures as Singleton while it depends on MovieRentalDbContext, which is Scoped by default. Is not possible to inject a Scoped service (DbContext) into a Singleton service. 

	Changed from Singleton to Scoped:
```csharp
	builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();
	builder.Services.AddScoped<IMovieFeatures, MovieFeatures>();
```

 * The rental class has a method to save, but it is not async, can you make it async and explain to us what is the difference?
 * **R:** The synchronous blocks the thread while waiting for database operations. Limited scalability and the asynchronous releases the thread back to the pool during the operations. It improves scalability without blocking threads, which is critical for web APIs.


 * Please finish the method to filter rentals by customer name, and add the new endpoint.
 * **R:** I created a method that searches rentals by customer name. I used Include() to load the Movie and Customer data together with the rentals, so we don't need multiple database calls. I chose Contains() instead of checking for exact matches because it's more user-friendly - if you search "Bebiana", it will find both "Bebiana Oliveira" and "Bebiana Santos". I added AsNoTracking() because it makes read-only queries faster since EF doesn't need to track changes. The endpoint is a simple GET request at /rental/customer/name/{customerName}.

   
 * We noticed we do not have a table for customers, it is not good to have just the customer name in the rental. Can you help us add a new entity for this? Don't forget to change the customer name field to a foreign key, and fix your previous method!
 * **R:** Storing just the customer name in rentals means we repeat the same name multiple times, which wastes space and can cause typos. With a separate Customer table, we save each customer once and link rentals to them using an ID. This way we can also store extra info like email and phone, and the database makes sure we don't create rentals for customers that don't exist.

   
 * In the MovieFeatures class, there is a method to list all movies, tell us your opinion about it.
 * **R:** This method has a few problems. It's not async, so it blocks the thread while waiting for the database response. It has no pagination, so it loads all movies at once. If the database has 50,000 movies, it will try to return all 50,000 in one go, which is really slow and uses too much memory. Also, it uses change tracking even though we're just reading data, which adds unnecessary overhead.

   
 * No exceptions are being caught in this api, how would you deal with these exceptions?
 * **R:** I created a global exception that catches all unhandled exceptions in one place. This way I don't need to add try-catch blocks everywhere.


## Challenge (Nice to have)
We need to implement a new feature in the system that supports automatic payment processing. Given the advancements in technology, it is essential to integrate multiple payment providers into our system.

Here are the specific instructions for this implementation:

* Payment Provider Classes:
    * In the "PaymentProvider" folder, you will find two classes that contain basic (dummy) implementations of payment providers. These can be used as a starting point for your work.
* RentalFeatures Class:
    * Within the RentalFeatures class, you are required to implement the payment processing functionality.
* Payment Provider Designation:
    * The specific payment provider to be used in a rental is specified in the Rental model under the attribute named "PaymentMethod".
* Extensibility:
    * The system should be designed to allow the addition of more payment providers in the future, ensuring flexibility and scalability.
* Payment Failure Handling:
    * If the payment method fails during the transaction, the system should prevent the creation of the rental record. In such cases, no rental should be saved to the database.
