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
    public class DaneFirmaKontaktService : IDaneFirmaKontaktService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public DaneFirmaKontaktService(IHttpClientFactory httpClientFactory, AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClientFactory = httpClientFactory;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<IEnumerable<DaneFirmaKontaktDto>> SelectByFirma(int stfID)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<DaneFirmaKontaktDto>>($"DaneFirmaKontakt/SelectByFirma/{stfID}");

            return result ?? Enumerable.Empty<DaneFirmaKontaktDto>();
        }

        public async Task<IEnumerable<TypKontaktLookupDto>> SelectTypKontaktLookup()
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);
            var result = await httpClient.GetFromJsonAsync<IEnumerable<TypKontaktLookupDto>>("DaneFirmaKontakt/SelectTypKontaktLookup");

            return result ?? Enumerable.Empty<TypKontaktLookupDto>();
        }

        public async Task<ResponseMessage> Insert(DaneFirmaKontaktDto kontakt)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(kontakt), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("DaneFirmaKontakt/Insert", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, null);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, null);
            }
        }

        public async Task<ResponseMessage> Update(int fkoID, DaneFirmaKontaktDto kontakt)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(kontakt), Encoding.UTF8, "application/json");
                var response = await httpClient.PutAsync($"DaneFirmaKontakt/Update/{fkoID}", content);
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, fkoID);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, fkoID);
            }
        }

        public async Task<ResponseMessage> Delete(int fkoID)
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                var response = await httpClient.DeleteAsync($"DaneFirmaKontakt/Delete/{fkoID}");
                var apiResponse = await response.Content.ReadAsStringAsync();

                return new ResponseMessage((int)response.StatusCode, apiResponse, fkoID);
            }
            catch (Exception ex)
            {
                return new ResponseMessage(600, ex.Message, fkoID);
            }
        }
    }
}