using System;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using Unity.VisualScripting;
using UnityEngine.UI;
public class AdsManager : MonoBehaviour
{
    // Art des Ads definieren
    BannerView bannerView;
    AdSize adSize = new AdSize(320, 100);
    [SerializeField]
    Button privacyButton;


    // AD-Id muss angegeben werden 
    // Dabei sind ADs-Ids Plattformabhängig
#if UNITY_ANDROID
    private const string AD_UNIT_ID = "ca-app-pub-3940256099942544/6300978111";
#else
    private const string AD_UNIT_ID = "unexpected";
#endif


    void Awake()
    {
        MobileAds.Initialize((InitializationStatus initstatus) =>
        {
            if (initstatus == null)
            {
                Debug.LogError("Google Mobile Ads initialization failed.");
                return;
            }

            Debug.Log("Google Mobile Ads initialization complete.");

         
        });

        // Ein neues Ads wird erstellt mit den angegebenen Parameter
        bannerView = new BannerView(AD_UNIT_ID, adSize, AdPosition.Top);
    }


    
    void Start()
    {
        Einwilligung();

        if (ConsentInformation.CanRequestAds())
        {
            // AdRequest um den Ad anzuzeigen
            AdRequest request = new AdRequest();
            bannerView.LoadAd(request);

        }

        UpdatePrivacyButton();

    }


    void Einwilligung()
    {
        // Create a ConsentRequestParameters object.
        ConsentRequestParameters requestParameters = new ConsentRequestParameters();

        // Request an update of the user's consent information.
        ConsentInformation.Update(requestParameters, (FormError error) => {


            // Laden des Formulars für die Einwilligung wenn nötig
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                if (formError != null)
                {
                    // Consent gathering failed.
                    Debug.LogError("Error loading/showing consent form: " + formError.Message);
                }
            });
        });


        

    }

    void UpdatePrivacyButton()
    {
        if (privacyButton != null)
        {
            // Enable the button only if a privacy options entry point is required.
            privacyButton.interactable =
                ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        }
    }


    public void ShowPrivacyOptionsForm()
    {
        ConsentForm.ShowPrivacyOptionsForm((FormError showError) =>
        {
            if (showError != null)
            {
                Debug.LogError("Error showing privacy options form: " + showError.Message);
            }
        });
    }


}
