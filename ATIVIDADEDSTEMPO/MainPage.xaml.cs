using ATIVIDADEDSTEMPO.Models;
using ATIVIDADEDSTEMPO.Services;
using System.Threading.Tasks;
using Microsoft.Maui.Networking;

namespace ATIVIDADEDSTEMPO
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await DisplayAlert("Sem Conexão", "Por favor, verifique sua conexão com a internet e tente novamente.", "OK");
                return; // Para a execução do método se não houver internet
            }

            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if(t != null) 
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                            $"Longitude: {t.lon} \n" +
                            $"Nascer do Sol: {t.sunrise} \n" +
                            $"Por do Sol: {t.sunset} \n" +
                            $"Temp Máx: {t.temp_max} \n" +
                            $"Temp Min: {t.temp_min} \n" +
                            $"Clima: {t.description} \n" +
                            $"Vel. do vento: {t.speed} \n" +
                            $"Visibilidade: {t.visibility} \n";


                        lbl_res.Text = dados_previsao;
                    }
                    else 
                    { 
                        lbl_res.Text = "Sem dados de Previsão";
                    }
                }
                else
                {
                    await DisplayAlert("Atenção", "Preencha o nome da cidade.", "OK");
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");

            }
        }

    }
}
