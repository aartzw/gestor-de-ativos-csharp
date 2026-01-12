namespace GestorDeAtivos.Models
{
    class Asset
    {
        private int id;
        private string name;
        private string type;
        private string status;
        private string responsible;

        public int Id
        {
            get { return id; }
            set
            {
                if (value > 0)
                    id = value;
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
            }
        }

        public string Type
        {
            get { return type; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    type = value;
            }
        }

        public string Status
        {
            get { return status; }
            set
            {
                if (value == "Ativo" || value == "Manutenção" || value == "Baixado")
                    status = value;
            }
        }

        public string Responsible
        {
            get { return responsible; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    responsible = value;
            }
        }
    }
}
