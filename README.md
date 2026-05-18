# aws-orderflow
This project is a cloud‑native order processing system

# OrderFlow — Event‑Driven Microservice Architecture (C#, .NET, AWS SQS)
This is an AWS OrderFlow/Processing API that is a lightweight but production‑style microservice system built with .NET 8, Amazon SQS, and Background Worker Services.
It demonstrates how to build a fully asynchronous, decoupled order processing pipeline using cloud messaging.

# Architecture Overview
OrderFlow consists of two independent applications:

# 1. OrderApi (REST API)
A .NET Web API responsible for:

- Accepting new orders via HTTP POST
- Serializing the order payload
- Publishing messages to an Amazon SQS queue
- Returning immediate responses (non‑blocking)

# 2. OrderProcessor (Worker Service)
A background worker that:

- Continuously polls the SQS queue
- Receives and logs order messages
- Processes each order
- Deletes messages after successful handling
- Includes safe null checks to prevent crashes when the queue is empty

# 3. Amazon SQS (Message Queue)
Used as the communication layer between the API and the worker:

- Ensures reliable message delivery
- Decouples services
- Enables horizontal scaling
- Provides fault tolerance

# Technologies Used
- .Net 8
- C#
- Amazon SQS
- AWS SDK for .NET
- BackgroundService Worker
- Swagger / OpenAPI
- Dependency Injection
- Asynchronous Messaging
==========================================================
# Solution Structure
OrderFlow.sln
 ├── OrderApi
 │    ├── Controllers
 │    ├── Models
 │    └── Program.cs
 │
 └── OrderProcessor
      ├── Worker.cs
      └── Program.cs
===========================================================
# End-to-End Flow

- Client sends a POST request to /orders
- OrderApi publishes the order to SQS
- OrderProcessor polls SQS
- Worker logs and processes the order
- Worker deletes the message from SQS

This creates a fully asynchronous, event‑driven pipeline.

# How to run the project:
1. Ensure both projects are in the same solution
OrderFlow.sln should contain:
- OrderApi
- OrderProcessor

2. Set Multiple Startup Projects
Visual Studio → Solution → Set Startup Projects  
Select:
- OrderApi → Start
- OrderProcessor → Start

3. Run the solution
- OrderProcessor console starts listening
- OrderApi opens Swagger UI
- POST an order
- Worker logs the message

#Example POST order:
{
  "id": "12345",
  "productName": "Camera",
  "quantity": 1
}



