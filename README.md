## Using the C# Model Context Protocol SDK

- GETTING STARTED WITH THE MCP SDK:
    - Creating and deploying an MCP server that can be used by AI services, whether in your applications or even something like GitHub Copilot, can unlock new potential.
    - In this course you'll learn to create, test, and deploy an MCP server that AI services can use.
    1. Explore how the C# MCP SDK can be used to create a simple server.
    2. Discover how to put your own APIs behind it, handle security properly, and test it.
    3. Use the server you created in an AI service: your own custom service or something like GitHub Copilot.
    - Introduction:
        - Two types of MCP servers:
            - Remote: Streamable HTTP.
            - Local: STDIO (standard i/o. Input and output.)
            - Use an API behind it.
            - Address security considerations.
            - Use it within an AI agent.
    - Requirements:
        - .NET SDK. And IDE of choice. Aspire for local developer experience.
            - And a container runtime. e.g.: Docker Desktop. (Rancher or Podman.)
    - The C# MCP SDK:
        - [NuGet](https://github.com/modelcontextprotocol/csharp-sdk):
            - ModelContextProtocol. Local standard i/o -based servers.
            - ModelContextProtocol.AspNetCore. Pipeline wiring for middleware and services.
    - MCP Features within SDK:
        - Tools: Execute API calls. DB queries. Or perform computations.
        - Resources: Provide context e.g.: files, DB schemas, etc via URI.
        - Prompts: Provide templated/standardized prompts (slash commands.)
        - STDIO for local servers or Streamable HTTP for remote servers.
        - Security through authentication and authorization.
        
- CREATING AN MCP SERVER FOR APIS:
- SECURITY CONSIDERATIONS FOR MCP SERVERS:
- USING AN MCP SERVER FROM AI AGENTS:
- CREATING DEVELOPER-TARGETED MCP SERVERS AND DEPLOYING THEM TO NUGET.ORG:
