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

    /*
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

            // Ein neues Ads wird erstellt mit den angegebenen Parameter
            bannerView = new BannerView(AD_UNIT_ID, adSize, AdPosition.Top);
        });

        
    }
    */
    private static bool _isInitialized = false;


    void Start()
    {   
        // Damit Ads auch Scenen übergreifend funktionieren
        MobileAdsEventExecutor.Initialize();
        
        // Bringt Einwilligung auf den aktuellsten Zustand
        UpdatePrivacyButton();

        // Wenn eingewilligt wurde zeige Ads
        if (ConsentInformation.CanRequestAds())
        {
            
            InitializeAds();
        }

        Consent();
        

    }

    void InitializeAds()
    {
        if (_isInitialized) 
        {
            return;
        }

        _isInitialized = true;

        MobileAds.Initialize((InitializationStatus initstatus) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (initstatus == null)
                {
                    Debug.LogError("Google Mobile Ads initialization failed.");
                    return;
                }

                Debug.Log("Google Mobile Ads initialization complete.");

                // Ein neues Ads wird erstellt mit den angegebenen Parameter
                bannerView = new BannerView(AD_UNIT_ID, adSize, AdPosition.Top);
                AdRequest request = new AdRequest();
                bannerView.LoadAd(request);
            });
            
            

        });
        

    }

    void Consent()
    {
        // Erstellen eines Einwilligungs Parameters
        ConsentRequestParameters requestParameters = new ConsentRequestParameters();

        // Setzen das Handy auf EU da wir nicht die Geolocation des Handys abfragen 
        requestParameters.ConsentDebugSettings = new ConsentDebugSettings
        {
            DebugGeography = DebugGeography.EEA,
            TestDeviceHashedIds = new List<string> { "728B22EDAA2EE0CA25285886E51D0ED7" } 
        };

        // Anfrage an Aktualisierungn der Einwilligungserklärung 
        ConsentInformation.Update(requestParameters, (FormError error) => {

            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (error != null)
                {
                    OnConsentFinished();
                    return;
                }
                // Laden des Formulars für die Einwilligung wenn nötig
                ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        // Einwilligungserlaubnis gescheitert
                        if (formError != null)
                        {
                            Debug.LogError("Error loading/showing consent form: " + formError.Message);
                        }
                        OnConsentFinished();
                    });

                });
            });

        });


        

    }

    void OnConsentFinished() 
    {
        UpdatePrivacyButton();

        if (ConsentInformation.CanRequestAds())
        {
            InitializeAds();
        }
    }


    // Einwilligung-Button zeigen wenn notwendig
    void UpdatePrivacyButton()
    {
        if (privacyButton != null)
        {
            // Aktiviert Button wenn keine Einwilligungsmeinung vorhanden ist
            privacyButton.interactable =
                ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        }
    }


    // Button gibt einem nochmal die Möglichkeit seine Meinung zu ändern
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

    public void ResetPrivacyOptions()
    {
        ConsentInformation.Reset();
        Consent();
    }

}
