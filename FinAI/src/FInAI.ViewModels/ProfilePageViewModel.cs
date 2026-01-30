using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinAI.ViewModels
{
    public class ProfilePageViewModel
    {
        public ProfileViewModel Profile { get; set; } = new();
        public ChangePasswordViewModel ChangePassword { get; set; } = new();
        public List<TestSessionViewModel> TestHistory { get; set; } = new List<TestSessionViewModel>();
    }
}
