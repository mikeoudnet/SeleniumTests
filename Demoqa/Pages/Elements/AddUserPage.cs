using SeleniumTests.Core.Elements;
using SeleniumTests.Demoqa.Extensions;
using SeleniumTests.Demoqa.Models;

namespace SeleniumTests.Demoqa.Pages.Elements
{
    public class AddUserPage : BasePage
    {
        private readonly Input _firstNameInput = new Input("//input[@id='firstName']", "First name input");
        private readonly Input _lastNameInput = new Input("//input[@id='lastName']", "Last name input");
        private readonly Input _emailInput = new Input("//input[@id='userEmail']", "Email input");
        private readonly Input _ageInput = new Input("//input[@id='age']", "Age input");
        private readonly Input _salaryInput = new Input("//input[@id='salary']", "Salary input");
        private readonly Input _departmentInput = new Input("//input[@id='department']", "Department input");
        private readonly Button _submitButton = new Button("//button[@id='submit']", "Submit button");

        private const string _uniqueLocator = "//*[@id='registration-form-modal']";

        public AddUserPage(string locator = _uniqueLocator) : base(locator) { }

        public void FillData(User user)
        {
            _firstNameInput.ClearAndTypeText(user.FirstName);
            _lastNameInput.ClearAndTypeText(user.LastName);
            _emailInput.ClearAndTypeText(user.Email);
            _ageInput.ClearAndTypeText(user.Age.ToString());
            _salaryInput.ClearAndTypeText(user.Salary.ToString());
            _departmentInput.ClearAndTypeText(user.Department);
        }
        public void SubmitButtonClick() => _submitButton.NavigateClick();
    }
}
