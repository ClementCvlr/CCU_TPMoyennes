using System;
using System.Collections.Generic;

namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse { get; private set; }
        public List<Eleve> eleves { get; private set; }
        public List<string> matieres { get; private set; }
        private const int MAX_ELEVES = 30;
        private const int MAX_MATIERES = 10;

        public Classe(string nom)
        {
            nomClasse = nom;
            eleves = new List<Eleve>();
            matieres = new List<string>();
        }

        public void ajouterEleve(string prenom, string nom)
        {
            if (eleves.Count < MAX_ELEVES)
            {
                eleves.Add(new Eleve(prenom, nom));
            }
        }

        public void ajouterMatiere(string matiere)
        {
            if (matieres.Count < MAX_MATIERES)
            {
                matieres.Add(matiere);
            }
        }

        public float moyenneMatiere(int matiereIndex)
        {
            if (eleves.Count == 0)
            {
                return 0f;
            }

            float sommeMoyennes = 0;
            int elevesAvecNotes = 0;

            for (int i = 0; i < eleves.Count; i++)
            {
                float moyenneEleve = eleves[i].moyenneMatiere(matiereIndex);
                if (moyenneEleve > 0)
                {
                    sommeMoyennes = sommeMoyennes + moyenneEleve;
                    elevesAvecNotes++;
                }
            }

            if (elevesAvecNotes == 0)
            {
                return 0f;
            }

            float moyenne = sommeMoyennes / elevesAvecNotes;
            return (float)Math.Truncate(moyenne * 100) / 100;
        }

        public float moyenneGeneral()
        {
            if (matieres.Count == 0)
            {
                return 0f;
            }

            float sommeMoyennes = 0;
            for (int i = 0; i < matieres.Count; i++)
            {
                sommeMoyennes = sommeMoyennes + moyenneMatiere(i);
            }

            float moyenne = sommeMoyennes / matieres.Count;
            return (float)Math.Truncate(moyenne * 100) / 100;
        }
    }
}
