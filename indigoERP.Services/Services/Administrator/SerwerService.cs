using indigoERP.Domain.ViewModels._Administracja;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using indigoERP.Service.Extensions;
using indigoERP.Service.Interfaces._Administrator;

namespace indigoERP.Service.Services._Administrator
{
    public class SerwerService : ISerwerService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public SerwerService(IHttpClientFactory httpClientFactory, AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClientFactory = httpClientFactory;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<SerwerInfoViewModel?> GetInfo()
        {
            var httpClient = await _httpClientFactory.CreateClientWithTokenAsync(_authenticationStateProvider);

            try
            {
                return await httpClient.GetFromJsonAsync<SerwerInfoViewModel>("Serwer/GetInfo");
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}