using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Models._Wspolne;
using indigoERP.Service.Extensions;
using indigoERP.Service.Interfaces._Slownik;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text;

namespace indigoERP.Service.Services._Slownik
{
    public class DaneFirmaService : IDaneFirmaService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public DaneFirmaService(IHttpClientFactory httpClientFactory, AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClientFactory = httpClientFactory;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<IEnumerable<DaneFirmaDto>> Select(string stfStatus)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<DaneFirmaDto>>($"DaneFirma/Select?stfStatus={stfStatus}");

            return result ?? Enumerable.Empty<DaneFirmaDto>();
        }

        public async Task<DaneFirmaDto?> Get(int stfID)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            return await httpClient.GetFromJsonAsync<DaneFirmaDto>($"DaneFirma/Get/{stfID}");
        }

        public async Task<ResponseMessage> Insert(DaneFirmaDto firma)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(firma), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("DaneFirma/Insert", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var nowa = JsonConvert.DeserializeObject<DaneFirmaDto>(apiResponse);

                    return new ResponseMessage((int)response.StatusCode, apiResponse, nowa?.stfID);
                }

                return new ResponseMessage((int)response.StatusCode, apiResponse, null);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, null);
            }
        }

        public async Task<ResponseMessage> Update(int stfID, DaneFirmaDto firma)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(firma), Encoding.UTF8, "application/json");
                var response = await httpClient.PutAsync($"DaneFirma/Update/{stfID}", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, stfID);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, stfID);
            }
        }
    }
}