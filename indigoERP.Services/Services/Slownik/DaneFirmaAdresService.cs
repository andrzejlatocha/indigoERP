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
    public class DaneFirmaAdresService : IDaneFirmaAdresService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public DaneFirmaAdresService(IHttpClientFactory httpClientFactory, AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClientFactory = httpClientFactory;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<IEnumerable<DaneFirmaAdresDto>> SelectByFirma(int stfID)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<DaneFirmaAdresDto>>($"DaneFirmaAdres/SelectByFirma/{stfID}");

            return result ?? Enumerable.Empty<DaneFirmaAdresDto>();
        }

        public async Task<IEnumerable<LookupDto>> SelectAdresTypLookup()
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<LookupDto>>("DaneFirmaAdres/SelectAdresTypLookup");

            return result ?? Enumerable.Empty<LookupDto>();
        }

        public async Task<IEnumerable<LookupDto>> SelectMiejscowoscLookup(string fraza)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<LookupDto>>($"DaneFirmaAdres/SelectMiejscowoscLookup?fraza={Uri.EscapeDataString(fraza)}");

            return result ?? Enumerable.Empty<LookupDto>();
        }

        public async Task<IEnumerable<LookupDto>> SelectPocztaLookup(string fraza)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<LookupDto>>($"DaneFirmaAdres/SelectPocztaLookup?fraza={Uri.EscapeDataString(fraza)}");

            return result ?? Enumerable.Empty<LookupDto>();
        }

        public async Task<ResponseMessage> Insert(DaneFirmaAdresDto adres)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(adres), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("DaneFirmaAdres/Insert", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, null);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, null);
            }
        }

        public async Task<ResponseMessage> Update(int fadID, DaneFirmaAdresDto adres)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(adres), Encoding.UTF8, "application/json");
                var response = await httpClient.PutAsync($"DaneFirmaAdres/Update/{fadID}", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, fadID);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, fadID);
            }
        }

        public async Task<ResponseMessage> Delete(int fadID)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var response = await httpClient.DeleteAsync($"DaneFirmaAdres/Delete/{fadID}");
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, fadID);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, fadID);
            }
        }
    }
}