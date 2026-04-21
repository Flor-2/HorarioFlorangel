using HorarioFlorangel.Models;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace HorarioFlorangel.Components.Pages
{
    partial class Grupo
    {
        private List<Models.Grupo>? _listGrupo { get; set; }
        private Models.Grupo _grupo { get; set; } = new Models.Grupo();
        private bool _create;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            _ = GetAll();
        }

        public async Task GetAll()
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.GetAsync("api/Grupoes"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Grupo>>(content);

                        if (content2 != null)
                        {
                            _listGrupo = content2;
                            StateHasChanged();
                        }
                    }
                }
            }
        }

        public void GetById(long id)
        {
            try
            {
                if (_listGrupo == null)
                    return;

                var obj = _listGrupo.Where(a => a.Id == id).FirstOrDefault();

                if (obj != null)
                {
                    _grupo = obj;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task Send()
        {
            using (var client = _http.CreateClient("Api"))
            {
                if (_create)
                {
                    using (var result = await client.PostAsJsonAsync($"api/Grupoes", JsonSerializer.Serialize(_grupo)))
                    {
                        if (result.IsSuccessStatusCode)
                        {
                            await GetAll();
                            _grupo = new Models.Grupo();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync($"api/Grupoes/{_grupo.Id}", JsonSerializer.Serialize(_grupo)))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            StateHasChanged();

                        }
                    }
                }
            }
        }

        public async Task Delete(Models.Grupo model)
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.DeleteAsync($"api/Grupoes/{model.Id}"))
                {
                    if (result.IsSuccessStatusCode)
                    {

                        await GetAll();
                        StateHasChanged();

                    }
                }
            }
        }
    }
}
