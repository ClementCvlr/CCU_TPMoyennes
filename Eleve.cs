using System;
using System.Collections.Generic;

namespace HNI_TPmoyennes
{
    class Eleve
    {
        public string prenom { get; private set; }
        public string nom { get; private set; }
        private List<Note> notes;
        private const int MAX_NOTES = 200;

        public Eleve(string p, string n)
        {
            prenom = p;
            nom = n;
            notes = new List<Note>();
        }

        public void ajouterNote(Note note)
        {
            if (notes.Count < MAX_NOTES)
            {
                notes.Add(note);
            }
        }

        public float moyenneMatiere(int matiereIndex)
        {
            float somme = 0;
            int nombreNotes = 0;

            for (int i = 0; i < notes.Count; i++)
            {
                if (notes[i].matiere == matiereIndex)
                {
                    somme = somme + notes[i].note;
                    nombreNotes++;
                }
            }

            if (nombreNotes == 0)
            {
                return 0f;
            }

            float moyenne = somme / nombreNotes;
            return (float)Math.Truncate(moyenne * 100) / 100;
        }

        public float moyenneGeneral()
        {
            if (notes.Count == 0)
            {
                return 0f;
            }

            List<int> matieres = new List<int>();
            for (int i = 0; i < notes.Count; i++)
            {
                int matiere = notes[i].matiere;
                bool dejaPresente = false;
                for (int j = 0; j < matieres.Count; j++)
                {
                    if (matieres[j] == matiere)
                    {
                        dejaPresente = true;
                        break;
                    }
                }
                if (!dejaPresente)
                {
                    matieres.Add(matiere);
                }
            }

            if (matieres.Count == 0)
            {
                return 0f;
            }

            float sommeMoyennes = 0;
            for (int i = 0; i < matieres.Count; i++)
            {
                sommeMoyennes = sommeMoyennes + moyenneMatiere(matieres[i]);
            }

            float moyenne = sommeMoyennes / matieres.Count;
            return (float)Math.Truncate(moyenne * 100) / 100;
        }
    }
}
