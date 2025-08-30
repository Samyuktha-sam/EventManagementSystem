const Request = new RequestHandler("http://localhost:88/Cin7.Eventz.API/", {
    Authorization: "Bearer token123"
});

Request.Get("event/venue")
    .then(Response =>
    {
        console.log("GET Response:", Response);
    })
    .catch(Error =>
    {
        console.error("GET Request Failed:", Error);
    });