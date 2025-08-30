using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Cin7.HTTP
{
    /// <summary>
    /// The RequestHandler simplifies making HTTP requests (GET, POST, PUT, DELETE) with support for request/response objects, custom headers, and content types.
    /// </summary>
    public class RequestHandler : IDisposable
    {
        #region " Variables "

        readonly HttpClient _Client;
        readonly Encoding _Encoding;

        #endregion

        #region " Method : Supportive "

        string GetMediaType(ContentType ContentType)
        {
            switch (ContentType)
            {
                case ContentType.JSON:
                    return "application/json";

                case ContentType.XML:
                    return "application/xml";

                default:
                    return "application/json";
            }
        }

        T GetResponse<T>(HttpResponseMessage Response)
        {
            return GetResponseAsync<T>(Response).RunAsSync();
        }

        async Task<T> GetResponseAsync<T>(HttpResponseMessage Response)
        {
            if (typeof(T) == typeof(string))
                return (T)(object)await Response.Content.ReadAsStringAsync();

            return (await Response.Content.ReadAsStringAsync()).Deserialize<T>();
        }

        StringContent GetPayload(object Payload, ContentType ContentType)
        {
            return new StringContent(Payload.Serialize(), _Encoding, GetMediaType(ContentType));
        }

        #endregion

        #region " Methods : Sync "

        public T Get<T>(string Path)
        {
            return GetResponse<T>(_Client.GetAsync(Path).RunAsSync());
        }

        public T Post<TRequest, T>(string Path, TRequest RequestObject, ContentType ContentType)
        {
            return GetResponse<T>(_Client.PostAsync(Path, GetPayload(RequestObject, ContentType)).RunAsSync());
        }

        public T Put<TRequest, T>(string Path, TRequest RequestObject, ContentType ContentType)
        {
            return GetResponse<T>(_Client.PutAsync(Path, GetPayload(RequestObject, ContentType)).RunAsSync());
        }

        public T Delete<T>(string Path)
        {
            return GetResponse<T>(_Client.DeleteAsync(Path).RunAsSync());
        }

        public T Download<T>(string Path)
        {
            return GetResponse<T>(_Client.GetAsync(Path).RunAsSync());
        }

        #endregion

        #region " Methods : Async "

        public async Task<T> GetAsync<T>(string Path)
        {
            return await GetResponseAsync<T>(await _Client.GetAsync(Path));
        }

        public async Task<T> PostAsync<TRequest, T>(string Path, TRequest RequestObject, ContentType ContentType)
        {
            return await GetResponseAsync<T>(await _Client.PostAsync(Path, GetPayload(RequestObject, ContentType)));
        }

        public async Task<T> PutAsync<TRequest, T>(string Path, TRequest RequestObject, ContentType ContentType)
        {
            return await GetResponseAsync<T>(await _Client.PutAsync(Path, GetPayload(RequestObject, ContentType)));
        }

        public async Task<T> DeleteAsync<T>(string Path)
        {
            return await GetResponseAsync<T>(await _Client.DeleteAsync(Path));
        }

        public async Task<T> DownloadAsync<T>(string Path)
        {
            return await GetResponseAsync<T>(await _Client.GetAsync(Path));
        }

        #endregion

        #region " Method : Dispose "

        public void Dispose()
        {
            _Client?.Dispose();
        }

        #endregion

        #region " Constructors "

        public RequestHandler(string BaseURL)
        {
            _Client = new HttpClient
            {
                BaseAddress = new Uri(BaseURL)
            };
            _Encoding = Encoding.UTF8;
            _Client.DefaultRequestHeaders.Accept.Clear();
        }

        public RequestHandler(string BaseURL, ContentType ContentType, KeyValuePair<string, string>[] Headers = null) : this(BaseURL)
        {
            _Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(GetMediaType(ContentType)));

            if (Headers == null)
                return;

            foreach (KeyValuePair<string, string> Header in Headers?.Where(H => !String.IsNullOrWhiteSpace(H.Key) && !String.IsNullOrWhiteSpace(H.Value)))
                _Client.DefaultRequestHeaders.Add(Header.Key, Header.Value);
        }

        #endregion
    }
}