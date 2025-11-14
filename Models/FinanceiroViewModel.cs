using System.Collections.Generic;
using CondominioApp.Models;
using login_e_cadastro.Models;

namespace CondominioApp.Models
{
    public class FinanceiroViewModel
    {
        public IEnumerable<ContaMensal> Contas { get; set; }
        public IEnumerable<ClienteInadimplente> Inadimplentes { get; set; }
    }
}
