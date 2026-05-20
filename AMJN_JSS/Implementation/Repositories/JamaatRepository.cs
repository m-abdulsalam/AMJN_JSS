using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.Models.Entities;
using AMJN_JSS.Repositories.Implementations;
using AMJN_JSS.JSSDBContext;

namespace AMJN_JSS.Implementation.Repositories
{
    public class JamaatRepository : BaseRepository<Jamaat>, IJamaatRepository
    {
        public JamaatRepository(JSSContext context) : base(context)
        {
        }
    }
}
