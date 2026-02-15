namespace Cifrario_Vigenere
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string alfabetoCompleto = "abcdefghijklmnopqrstuvwxyz";

            string testoOriginale = "ieri al mare",chiaveCifratura = "baia",testoSenzaSpazi, chiaveRipetuta = "", testoCifratoFinale = "";

            string[] paroleTesto = testoOriginale.Split(' ');

            testoSenzaSpazi = string.Join("", paroleTesto);

            int indiceChiaveCorrente = 0;

            for (int indiceTesto = 0; indiceTesto < testoSenzaSpazi.Length; indiceTesto++)
            {
                chiaveRipetuta = chiaveRipetuta + chiaveCifratura[indiceChiaveCorrente];
                indiceChiaveCorrente = indiceChiaveCorrente + 1;

                if (indiceChiaveCorrente == chiaveCifratura.Length)
                {
                    indiceChiaveCorrente = 0;
                }
            }

            int posizioneLetteraTesto = 0;
            int posizioneLetteraChiave = 0;
            int posizioneLetteraCifrata;

            for (int indiceTesto = 0; indiceTesto < testoSenzaSpazi.Length; indiceTesto++)
            {

                posizioneLetteraTesto = alfabetoCompleto.IndexOf(testoSenzaSpazi[indiceTesto]);

                posizioneLetteraChiave = alfabetoCompleto.IndexOf(chiaveRipetuta[indiceTesto]);

                posizioneLetteraCifrata = posizioneLetteraTesto + posizioneLetteraChiave + 1;

                if (posizioneLetteraCifrata > 25)
                {
                    posizioneLetteraCifrata = 0 + (posizioneLetteraCifrata - 25);
                }
                else
                {
                    testoCifratoFinale = testoCifratoFinale + alfabetoCompleto[posizioneLetteraCifrata];
                }

            }

            Console.Write(testoCifratoFinale);

        }
    }
}
