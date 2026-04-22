using G_NET_7_EF1.Context;

using var context = new BookStoreContext();

// Ensure DB is created
context.Database.EnsureCreated();

Console.WriteLine("Database Created Successfully!");
