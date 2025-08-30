/// <summary>
/// Author : Samyuktha Vimalanathan
/// Date : 20/12/2024
/// Description : A utility class for handling API communications using the native Fetch API.
///               Supports GET, POST, PUT, and DELETE methods, enhancing reusability for API calls.
/// </summary>

class RequestHandler
{
    /**
     * Default Success Callback for Handling Responses.
     * @param {Object} Response - The Response from the Server.
     * @returns {Object|null} - Returns the Response Data or Null.
     */
    DefaultSuccessCallback(Response)
    {
        if (Array.isArray(Response) || typeof Response === 'object')
            return Response;

         else
        {
            throw new Error(`Unexpected Response Format: ${Response}`);
            return null;
        }
    }

    /**
     * Default Error Callback for Handling Errors.
     * @param {string} Status - The Status of the Request.
     * @param {string} Error - The Error Message.
     */
    DefaultErrorCallback(Status, Error)
    {
        throw new Error(`Error: ${Status} - ${Error}`);
    }

    /**
     * Sends an AJAX Request to the Server.
     * @param {Object} Options - Configuration Object for the Request.
     * @returns {Promise} - A Promise Resolving the Server Response.
     */
    SendRequest(Options)
    {
        return $.ajax({
            url: this.BaseUrl + Options.Endpoint,
            type: Options.Method,
            data: Options.Data ? JSON.stringify(Options.Data) : null,
            contentType: Options.ContentType || "application/json",
            dataType: "json",
            headers: this.Headers,
            beforeSend: Options.BeforeSend || undefined,
            success: Options.Success || this.DefaultSuccessCallback,
            error: Options.Error || this.DefaultErrorCallback,
            complete: Options.Callback || undefined
        });

    }

    /**
     * Performs a GET Request.
     * @param {string} Endpoint - API Endpoint.
     * @returns {Promise} - A Promise Resolving the Server Response.
     */
    Get(Endpoint)
    {
        return this.SendRequest({ Endpoint: Endpoint, Method: "GET" });
    }

    /**
     * Performs a POST Request.
     * @param {string} Endpoint - API Endpoint.
     * @param {Object} Payload - Data to Send with the Request.
     * @returns {Promise} - A Promise Resolving the Server Response.
     */
    Post(Endpoint, Payload)
    {
        return this.SendRequest({ Endpoint: Endpoint, Method: "POST", Data: Payload });
    }

    /**
     * Performs a PUT Request.
     * @param {string} Endpoint - API Endpoint.
     * @param {Object} Payload - Data to Send with the Request.
     * @returns {Promise} - A Promise Resolving the Server Response.
     */
    Put(Endpoint, Payload)
    {
        if (!Payload) throw new Error("PUT Request Requires a Payload");
        return this.SendRequest({ Endpoint: Endpoint, Method: "PUT", Data: Payload });
    }

    /**
     * Performs a DELETE Request.
     * @param {string} Endpoint - API Endpoint.
     * @returns {Promise} - A Promise Resolving the Server Response.
     */
    Delete(Endpoint)
    {
        return this.SendRequest({ Endpoint: Endpoint, Method: "DELETE" }); 
    }

    /**
     * Constructor for requestHandler.
     * @param {string} BaseUrl - The Base URL for the API Server.
     * @param {Object} Headers - Custom Headers to Include with Each Request.
     */
    constructor(BaseUrl, Headers = {})
    {
        this.BaseUrl = BaseUrl || "";
        this.Headers = Headers;
    }
}