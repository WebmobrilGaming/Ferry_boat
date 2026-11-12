using DebugUtils;
using DG.Tweening;
using Ferry_boat.Assets.Scripts.Web;
using GF;
using Newtonsoft.Json;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Audio.ProcessorInstance;
namespace Ferry.Screens
{
    public class LoginScreen : BaseScreen<ScreenType>
    {
        public Button newUserBtn;
        public Button prevUserBtn;
        public Button submitNewUserBtn;
        public Button submitPrevUserBtn;
        public Button closePrevUserPanelBtn;
        public Button closeNewUserPanelBtn;
        public Transform newUserPanel;
        public Transform prevUserPanel;
        public Transform loginContentPanel;

        public TMP_InputField prevUsernameInput;
        public TMP_InputField newFirstNameInput;
        public TMP_InputField newLastNameInput;
        public TMP_InputField newUsernameInput;

        public TMP_Text newFirstNameErrorTxt;
        public TMP_Text newLastNameErrorTxt;
        public TMP_Text newUsernameErrorTxt;
        public TMP_Text prevUsernameErrorTxt;
        public TMP_Text prevUserDontExistTxt;
        public Button excalamationMark;
        public Button usernameisCaseSensitiveBox;
        
        protected override void OnEnable()
        {
            

            if (PlayerPrefs.HasKey("username"))
            {
                DebugUtils.DevDebug.Log($"Username is available: {PlayerPrefs.GetString("username")}", DebugColor.Pink);
                string username = PlayerPrefs.GetString("username");
                OnAutoLogin(username);
               // SwitchScreen(ScreenType.Home);
            }
            else
            {
                prevUserPanel.localScale = Vector3.zero;
                newUserPanel.localScale = Vector3.zero;
                loginContentPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);  
            }
            excalamationMark.onClick.AddListener(OnExclamationMarkClicked);
            usernameisCaseSensitiveBox.onClick.AddListener(OnUsernameAlreadyExistBoxClicked);
            newUserBtn.AddListener(null, CreateNewUser);
            prevUserBtn.AddListener(null, LogInPreviousUser);
            submitNewUserBtn.AddListener(null, SubmitNewUser);
            submitPrevUserBtn.AddListener(null, () =>
            {
                string prevUsername = prevUsernameInput.text.Trim();

                SubmitPrevUser(prevUsername);
            });
            closeNewUserPanelBtn.AddListener(null, CloseNewUserPanel);
            closePrevUserPanelBtn.AddListener(null, ClosePrevUserPanel);
            OnNewUserScreenDisable();
            OnPreviousUserScreenDisable();
            submitNewUserBtn.interactable = true;
            submitPrevUserBtn.interactable = true;
            newFirstNameInput.onValueChanged.AddListener(OnFirstNameValueChange);
            newLastNameInput.onValueChanged.AddListener(OnLastNameValueChnaged);
            newUsernameInput.onValueChanged.AddListener(OnNewUserNameValueChanged);
            prevUsernameInput.onValueChanged.AddListener(OnPrevUsernameValueChanged);
            
        }

        private void OnPrevUsernameValueChanged(string arg0)
        {
            prevUserDontExistTxt.text="";
        }

        private void OnNewUserNameValueChanged(string arg0)
        {
            newUsernameErrorTxt.text="";
        }

        private void OnLastNameValueChnaged(string arg0)
        {
            newLastNameErrorTxt.text="";
        }

        private void OnFirstNameValueChange(string arg0)
        {
            newFirstNameErrorTxt.text="";
        }

        private void ClosePrevUserPanel()
        {
            newUserPanel.localScale = Vector3.zero;
            OnPreviousUserScreenDisable();
            prevUserPanel.DOScale(0, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
            {
                loginContentPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);
            });
        }

        private void CloseNewUserPanel()
        {
            prevUserPanel.localScale = Vector3.zero;
            OnNewUserScreenDisable();
            newUserPanel.DOScale(0, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
            {
                loginContentPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);
            });
        }

        private void SubmitPrevUser(string username)
        {
           // string prevUsername = prevUsernameInput.text.Trim();
             submitPrevUserBtn.interactable = false;
            if (string.IsNullOrEmpty(username) || username.Length < 3)
            {
                prevUserDontExistTxt.text = "Please enter your username";
                submitPrevUserBtn.interactable = true;
                return;
            }
            var request = new CreatePlayer("previous", username);
            APIManager.PostAPI<UserDetails>(new RequestData(Netconfig.RequestType.LoginPlayer, request), OnLogin);
        }
        private void OnAutoLogin(string username)
        {
            DevDebug.Log("Auto Login Called",DebugColor.Green);
            var request = new CreatePlayer("previous", username);
            APIManager.PostAPI<UserDetails>(new RequestData(Netconfig.RequestType.LoginPlayer, request), AutoLoginResponse);
        }

        private void AutoLoginResponse(UserDetails details, GF.Response response)
        {
            if (details.success)
            {
                UserDataManager.Instance.SignIn(details);
                PlayerPrefs.SetString("username", details.data.username);
                SwitchScreen(ScreenType.Home);
            }
            else
            {
                Debug.LogWarning("User Not Found In Database");
                PlayerPrefs.DeleteAll();
                prevUserPanel.localScale = Vector3.zero;
                newUserPanel.localScale = Vector3.zero;
                loginContentPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);
                OnNewUserScreenDisable();
                OnPreviousUserScreenDisable();
                submitNewUserBtn.interactable = true;
                submitPrevUserBtn.interactable = true;
            }
        }

        private void OnLogin(UserDetails details,GF.Response response)
        {
          
            if (details.success)
            {
                UserDataManager.Instance.SignIn(details);
                PlayerPrefs.SetString("username",details.data.username);
                SwitchScreen(ScreenType.Home);
            }
            else
            {
                //PlayerPrefs.DeleteAll();
                string prevUsername = prevUsernameInput.text.Trim();
                prevUserDontExistTxt.text="User Doesn't exist";
                submitPrevUserBtn.interactable = true;

                // var request = new CreatePlayer("new", prevUsername, $"New player{UnityEngine.Random.Range(0, 999)}", $"wos{UnityEngine.Random.Range(0, 999)}");
                // APIManager.PostAPI<UserDetails>(new RequestData(Netconfig.RequestType.CreatePlayer, request), OnReceivedNewUser);
            }
           
        }

        private void SubmitNewUser()
        {
            string firstName = newFirstNameInput.text.Trim();
            string lastName = newLastNameInput.text.Trim();
            string username = newUsernameInput.text.Trim();
            ValidDetails(firstName,lastName,username);
            if (!ValidDetails(firstName, lastName, username)) return;
            var request = new CreatePlayer("new", username, firstName, lastName);
            APIManager.PostAPI<UserDetails>(new RequestData(Netconfig.RequestType.CreatePlayer, request), OnReceivedNewUser);
        }

        private void OnReceivedNewUser(UserDetails details,GF.Response response)
        {
            if (details.success)
            {
                UserDataManager.Instance.SignIn(details);


                PlayerPrefs.SetString("username",details.data.username);
                SwitchScreen(ScreenType.Home);
            }
            else
            {
                Utils.ShowOkPopup("Error", response.message, null);
                Debug.LogWarning(response.message);
            }
        }

        private bool ValidDetails(string firstName, string lastName, string username)
        {
            newUsernameErrorTxt.text="";
            newFirstNameErrorTxt.text="";
            newLastNameErrorTxt.text="";
            bool status = true;
            if (string.IsNullOrEmpty(firstName))
            {
                status = false;
                newFirstNameErrorTxt.text = "First name should not be empty";
                return status;
            }
            if (firstName.Length < 3)
            {
                status = false;
                newFirstNameErrorTxt.text = "First name length should be greater than or equal to 3";
                return status;
            }
            if (string.IsNullOrEmpty(lastName))
            {
                status = false;
                newLastNameErrorTxt.text = "Last name should not be empty";
                return status;
            }
            if (string.IsNullOrEmpty(username))
            {
                status = false;
                newUsernameErrorTxt.text = "Username should not be empty";
                return status;
            }
            if (username.Length < 3)
            {
                status = false;
                newUsernameErrorTxt.text = "Username length should be greater than or equal to 3";
                return status;
            }
            if(newUsernameInput.text.Contains(" "))
            {
                status = false;
                newUsernameErrorTxt.text = "Username can only contain letters, numbers, and special characters";
                return status;
            }
            return status;
        }

        private void LogInPreviousUser()
        {
            loginContentPanel.DOScale(0, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
            {
                newUserPanel.localScale = Vector3.zero;
                prevUserPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);
            });
        }

        private void CreateNewUser()
        {
            loginContentPanel.DOScale(0, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
            {
                prevUserPanel.localScale = Vector3.zero;
                newUserPanel.DOScale(1, 0.5f).SetEase(Ease.OutBack);
            });
        }
        protected override void OnDisable()
        {
            newUserBtn.RemoveListener();
            prevUserBtn.RemoveListener();
            submitNewUserBtn.RemoveListener();
            submitPrevUserBtn.RemoveListener();
            usernameisCaseSensitiveBox.onClick.RemoveAllListeners();
            excalamationMark.onClick.RemoveAllListeners();
        }
        private void OnNewUserScreenDisable()
        {
            newFirstNameErrorTxt.text="";
            newLastNameErrorTxt.text="";
            newUsernameErrorTxt.text="";
            newFirstNameInput.text = "";
            newLastNameInput.text = "";
            newUsernameInput.text="";
            usernameisCaseSensitiveBox.gameObject.SetActive(false);
        
        }
        private void OnPreviousUserScreenDisable()
        {
            prevUsernameInput.text="";
            prevUsernameErrorTxt.text="";
            prevUserDontExistTxt.text="";
        }
        private void OnExclamationMarkClicked()
        {
            usernameisCaseSensitiveBox.gameObject.SetActive(true);
        }
        private void OnUsernameAlreadyExistBoxClicked()
        {
            usernameisCaseSensitiveBox.gameObject.SetActive(false);
        }

    }
}
