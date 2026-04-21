using System.Text.Json;

namespace HorarioFlorangel.Components.Pages
{
    partial class Aula
    {
        private List<Models.Aula>? _listAula { get; set; }
        private Models.Aula _aula { get; set; } = new Models.Aula();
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
                using (var result = await client.GetAsync("api/Aulas"))
                {
                    if (result.IsSuccessStatusCode)
                    {
                        string content = await result.Content.ReadAsStringAsync();

                        var content2 = JsonSerializer.Deserialize<List<Models.Aula>>(content);

                        if (content2 != null)
                        {
                            _listAula = content2;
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
                if (_listAula == null)
                    return;

                var obj = _listAula.Where(a => a.Id == id).FirstOrDefault();

                if (obj != null)
                {
                    _aula = obj;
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
                    using (var result = await client.PostAsJsonAsync("api/Aulas", _aula))
                    {
                        if (result.IsSuccessStatusCode)
                        {

                            await GetAll();
                            _aula = new Models.Aula();
                            StateHasChanged();

                        }
                    }
                }
                else
                {
                    using (var result = await client.PutAsJsonAsync($"api/Aulas/{_aula.Id}", _aula))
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

        public async Task Delete(Models.Aula model)
        {
            using (var client = _http.CreateClient("Api"))
            {
                using (var result = await client.DeleteAsync($"api/Aulas/{model.Id}"))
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
