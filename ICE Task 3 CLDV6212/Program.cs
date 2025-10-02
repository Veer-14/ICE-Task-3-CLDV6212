using Azure;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System;
using System.Threading.Tasks;

namespace ICETask3CLDV6212
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Queue Storage client library - .NET quickstart sample");

            // Retrieve the connection string from an environment variable
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=tasveerstores;AccountKey=RRAIuvUOSxpkAwxWPinp7xUJ+ixl83ui3peYqC+bGwz+clavuaTYaovHhhEfsw3ErL6ObuFHtIoo+ASt0hQ5MA==;EndpointSuffix=core.windows.net";

            // Create a unique name for the queue
            string queueName = "quickstartqueues-" + Guid.NewGuid().ToString();

            // Instantiate a QueueClient to create and interact with the queue
            QueueClient queueClient = new QueueClient(connectionString, queueName);

            Console.WriteLine($"Creating queue: {queueName}");

            // Create the queue
            await queueClient.CreateAsync();

            Console.WriteLine("\nAdding messages to the queue...");

            // Send several messages to the queue
            await queueClient.SendMessageAsync("First message");
            await queueClient.SendMessageAsync("Second message");

            // Send a third message and save the receipt
            SendReceipt receipt = await queueClient.SendMessageAsync("Third message");

            Console.WriteLine("\nPeek at the messages in the queue...");

            // Peek at messages in the queue
            PeekedMessage[] peekedMessages = await queueClient.PeekMessagesAsync(maxMessages: 10);

            foreach (PeekedMessage peekedMessage in peekedMessages)
            {
                Console.WriteLine($"Message: {peekedMessage.MessageText}");
            }

            Console.WriteLine("\nUpdating the third message in the queue...");

            // Update a message using the saved receipt from sending the message
            await queueClient.UpdateMessageAsync(receipt.MessageId, receipt.PopReceipt, "Third message has been updated");

            // Get queue properties
            QueueProperties properties = await queueClient.GetPropertiesAsync();

            // Retrieve the approximate message count
            int cachedMessagesCount = properties.ApproximateMessagesCount;

            Console.WriteLine($"Number of messages in queue: {cachedMessagesCount}");

            Console.WriteLine("\nReceiving messages from the queue...");

            // Get messages from the queue
            QueueMessage[] messages = await queueClient.ReceiveMessagesAsync(maxMessages: 10);

            Console.WriteLine("\nPress Enter key to 'process' messages and delete them from the queue...");
            Console.ReadLine();

            // Process and delete messages
            foreach (QueueMessage message in messages)
            {
                Console.WriteLine($"Message: {message.MessageText}");
                await queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
            }

            Console.WriteLine("\nPress Enter key to delete the queue...");
            Console.ReadLine();

            // Clean up
            Console.WriteLine($"Deleting queue: {queueClient.Name}");
            await queueClient.DeleteAsync();

            Console.WriteLine("Done");
        }
    }
}
