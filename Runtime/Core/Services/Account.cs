#if UNI_TASK
using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Extensions;
using UnityEngine;

namespace Appwrite.Services
{
    public class Account : Service
    {
        public Account(Client client) : base(client)
        {
        }

        /// <summary>
        /// <para>
        /// Get the currently logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.User> Get()
        {
            var apiPath = "/account";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to allow a new user to register a new account in your
        /// project. After the user registration completes successfully, you can use
        /// the
        /// [/account/verfication](https://appwrite.io/docs/references/cloud/client-web/account#createVerification)
        /// route to start verifying the user email address. To allow the new user to
        /// login to their new account, you need to create a new [account
        /// session](https://appwrite.io/docs/references/cloud/client-web/account#createEmailSession).
        /// </para>
        /// </summary>
        public UniTask<Models.User> Create(string userId, string email, string password, string? name = null)
        {
            var apiPath = "/account";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "email", email },
                { "password", password },
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get a list of the OAuth2 consents the current user has given to third-party
        /// apps.
        /// </para>
        /// </summary>
        public UniTask<Models.Oauth2ConsentList> ListConsents(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/account/consents";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Oauth2ConsentList Convert(Dictionary<string, object> it) =>
                Models.Oauth2ConsentList.From(map: it);

            return _client.Call<Models.Oauth2ConsentList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get an OAuth2 consent the current user has given to a third-party app by
        /// its unique ID.
        /// </para>
        /// </summary>
        public UniTask<Models.Oauth2Consent> GetConsent(string consentId)
        {
            if (consentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"consentId\"");
            }

            var apiPath = "/account/consents/{consentId}"
                .Replace("{consentId}", Client.EncodePath(consentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Oauth2Consent Convert(Dictionary<string, object> it) =>
                Models.Oauth2Consent.From(map: it);

            return _client.Call<Models.Oauth2Consent>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete an OAuth2 consent by its unique ID. All token families issued under
        /// the consent are revoked, and the app must ask for consent again to regain
        /// access.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteConsent(string consentId)
        {
            if (consentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"consentId\"");
            }

            var apiPath = "/account/consents/{consentId}"
                .Replace("{consentId}", Client.EncodePath(consentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Get a list of the token families issued under an OAuth2 consent. Each entry
        /// represents one authorized device or session; the token secrets themselves
        /// are never returned.
        /// </para>
        /// </summary>
        public UniTask<Models.Oauth2ConsentTokenList> ListConsentTokens(string consentId, List<string>? queries = null, bool? total = null)
        {
            if (consentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"consentId\"");
            }

            var apiPath = "/account/consents/{consentId}/tokens"
                .Replace("{consentId}", Client.EncodePath(consentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Oauth2ConsentTokenList Convert(Dictionary<string, object> it) =>
                Models.Oauth2ConsentTokenList.From(map: it);

            return _client.Call<Models.Oauth2ConsentTokenList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get a token family issued under an OAuth2 consent by its unique ID. The
        /// token secrets themselves are never returned.
        /// </para>
        /// </summary>
        public UniTask<Models.Oauth2ConsentToken> GetConsentToken(string consentId, string tokenId)
        {
            if (consentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"consentId\"");
            }

            if (tokenId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tokenId\"");
            }

            var apiPath = "/account/consents/{consentId}/tokens/{tokenId}"
                .Replace("{consentId}", Client.EncodePath(consentId))
                .Replace("{tokenId}", Client.EncodePath(tokenId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Oauth2ConsentToken Convert(Dictionary<string, object> it) =>
                Models.Oauth2ConsentToken.From(map: it);

            return _client.Call<Models.Oauth2ConsentToken>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete a token family issued under an OAuth2 consent by its unique ID. The
        /// access and refresh tokens of the family stop working immediately; other
        /// token families and the consent itself are unaffected.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteConsentToken(string consentId, string tokenId)
        {
            if (consentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"consentId\"");
            }

            if (tokenId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tokenId\"");
            }

            var apiPath = "/account/consents/{consentId}/tokens/{tokenId}"
                .Replace("{consentId}", Client.EncodePath(consentId))
                .Replace("{tokenId}", Client.EncodePath(tokenId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Create an account switching device. A device is a container, scoped to one
        /// browser or app install, that holds multiple sessions and tracks which one
        /// is active. Once a device exists, session creation endpoints attach the new
        /// session to it automatically, so a single browser can stay signed in to
        /// several accounts and switch between them. A device holds at most one
        /// session per user: signing in again as a user it already holds replaces that
        /// user's session. The device lives as long as its newest session.
        /// 
        /// The device secret is returned in a cookie. Run this on app start: if the
        /// browser already has a valid device, the existing one is returned with the
        /// same status code instead of an error, so it is always safe to call.
        /// 
        /// Every session that joins the device rotates the device secret and re-issues
        /// the cookie, so an earlier copy of the secret stops working. A client that
        /// keeps the secret itself, rather than relying on the cookie, must replace it
        /// from each session response.
        /// </para>
        /// </summary>
        public UniTask<Models.Device> CreateDevice()
        {
            var apiPath = "/account/devices";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Device Convert(Dictionary<string, object> it) =>
                Models.Device.From(map: it);

            return _client.Call<Models.Device>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the account switching device for the current browser, including every
        /// session it holds, the name of the user each session belongs to, and the ID
        /// of the active session. Use the string 'current' to reference the current
        /// browser's device.
        /// </para>
        /// </summary>
        public UniTask<Models.Device> GetDevice(string deviceId)
        {
            if (deviceId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deviceId\"");
            }

            var apiPath = "/account/devices/{deviceId}"
                .Replace("{deviceId}", Client.EncodePath(deviceId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Device Convert(Dictionary<string, object> it) =>
                Models.Device.From(map: it);

            return _client.Call<Models.Device>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete the account switching device for the current browser. Every session
        /// the device holds is signed out, each firing its own session delete event,
        /// the device is removed, and both the device and session cookies are cleared.
        /// Use the string 'current' to reference the current browser's device.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteDevice(string deviceId)
        {
            if (deviceId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deviceId\"");
            }

            var apiPath = "/account/devices/{deviceId}"
                .Replace("{deviceId}", Client.EncodePath(deviceId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Switch the active account on an account switching device to one of the
        /// sessions it holds. The chosen session becomes active and its secret is
        /// written to the browser's session cookie, so subsequent requests
        /// authenticate as that account. Use the string 'current' to reference the
        /// current browser's device.
        /// 
        /// Switching rotates the chosen session's secret. Any other holder of that
        /// session, such as a copy kept elsewhere, stops working, so a session should
        /// not be shared across devices.
        /// </para>
        /// </summary>
        public UniTask<Models.Session> UpdateDeviceSession(string deviceId, string sessionId)
        {
            if (deviceId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deviceId\"");
            }

            var apiPath = "/account/devices/{deviceId}/session"
                .Replace("{deviceId}", Client.EncodePath(deviceId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "sessionId", sessionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update currently logged in user account email address. After changing user
        /// address, the user confirmation status will get reset. A new confirmation
        /// email is not sent automatically however you can use the send confirmation
        /// email endpoint again to send the confirmation email. For security measures,
        /// user password is required to complete this request.
        /// This endpoint can also be used to convert an anonymous account to a normal
        /// one, by passing an email address and a new password.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdateEmail(string email, string password)
        {
            var apiPath = "/account/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "email", email },
                { "password", password }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the list of identities for the currently logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.IdentityList> ListIdentities(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/account/identities";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.IdentityList Convert(Dictionary<string, object> it) =>
                Models.IdentityList.From(map: it);

            return _client.Call<Models.IdentityList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete an identity by its unique ID.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteIdentity(string identityId)
        {
            if (identityId == "")
            {
                throw new AppwriteException("Missing required parameter: \"identityId\"");
            }

            var apiPath = "/account/identities/{identityId}"
                .Replace("{identityId}", Client.EncodePath(identityId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to create a JSON Web Token. You can use the resulting JWT
        /// to authenticate on behalf of the current user when working with the
        /// Appwrite server-side API and SDKs. The JWT secret is valid for 15 minutes
        /// from its creation and will be invalid if the user will logout in that time
        /// frame.
        /// </para>
        /// </summary>
        public UniTask<Models.JWT> CreateJWT(long? duration = null)
        {
            var apiPath = "/account/jwts";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "duration", duration }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.JWT Convert(Dictionary<string, object> it) =>
                Models.JWT.From(map: it);

            return _client.Call<Models.JWT>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the team memberships of the currently logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.MembershipList> ListMemberships(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/account/memberships";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MembershipList Convert(Dictionary<string, object> it) =>
                Models.MembershipList.From(map: it);

            return _client.Call<Models.MembershipList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Enable or disable MFA on an account.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdateMFA(bool mfa)
        {
            var apiPath = "/account/mfa";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "mfa", mfa }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Add an authenticator app to be used as an MFA factor. Verify the
        /// authenticator using the [verify
        /// authenticator](/docs/references/cloud/client-web/account#updateMfaAuthenticator)
        /// method.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.createMFAAuthenticator` instead.")]
        public UniTask<Models.MfaType> CreateMfaAuthenticator(Appwrite.Enums.AuthenticatorType type)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaType Convert(Dictionary<string, object> it) =>
                Models.MfaType.From(map: it);

            return _client.Call<Models.MfaType>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Add an authenticator app to be used as an MFA factor. Verify the
        /// authenticator using the [verify
        /// authenticator](/docs/references/cloud/client-web/account#updateMfaAuthenticator)
        /// method.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaType> CreateMFAAuthenticator(Appwrite.Enums.AuthenticatorType type)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaType Convert(Dictionary<string, object> it) =>
                Models.MfaType.From(map: it);

            return _client.Call<Models.MfaType>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Verify an authenticator app after adding it using the [add
        /// authenticator](/docs/references/cloud/client-web/account#createMfaAuthenticator)
        /// method.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.updateMFAAuthenticator` instead.")]
        public UniTask<Models.User> UpdateMfaAuthenticator(Appwrite.Enums.AuthenticatorType type, string otp)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Verify an authenticator app after adding it using the [add
        /// authenticator](/docs/references/cloud/client-web/account#createMfaAuthenticator)
        /// method.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdateMFAAuthenticator(Appwrite.Enums.AuthenticatorType type, string otp)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete an authenticator for a user by ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.deleteMFAAuthenticator` instead.")]
        public UniTask<object> DeleteMfaAuthenticator(Appwrite.Enums.AuthenticatorType type)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Delete an authenticator for a user by ID.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteMFAAuthenticator(Appwrite.Enums.AuthenticatorType type)
        {
            var apiPath = "/account/mfa/authenticators/{type}"
                .Replace("{type}", Client.EncodePath(type.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Begin the process of MFA verification after sign-in. Finish the flow with
        /// [updateMfaChallenge](/docs/references/cloud/client-web/account#updateMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.createMFAChallenge` instead.")]
        public UniTask<Models.MfaChallenge> CreateMfaChallenge(Appwrite.Enums.AuthenticationFactor factor)
        {
            var apiPath = "/account/mfa/challenges";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "factor", factor?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaChallenge Convert(Dictionary<string, object> it) =>
                Models.MfaChallenge.From(map: it);

            return _client.Call<Models.MfaChallenge>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Begin the process of MFA verification after sign-in. Finish the flow with
        /// [updateMfaChallenge](/docs/references/cloud/client-web/account#updateMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaChallenge> CreateMFAChallenge(Appwrite.Enums.AuthenticationFactor factor)
        {
            var apiPath = "/account/mfa/challenges";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "factor", factor?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaChallenge Convert(Dictionary<string, object> it) =>
                Models.MfaChallenge.From(map: it);

            return _client.Call<Models.MfaChallenge>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Complete the MFA challenge by providing the one-time password. Finish the
        /// process of MFA verification by providing the one-time password. To begin
        /// the flow, use
        /// [createMfaChallenge](/docs/references/cloud/client-web/account#createMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.updateMFAChallenge` instead.")]
        public UniTask<Models.Session> UpdateMfaChallenge(string challengeId, string otp)
        {
            var apiPath = "/account/mfa/challenges";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "challengeId", challengeId },
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Complete the MFA challenge by providing the one-time password. Finish the
        /// process of MFA verification by providing the one-time password. To begin
        /// the flow, use
        /// [createMfaChallenge](/docs/references/cloud/client-web/account#createMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        public UniTask<Models.Session> UpdateMFAChallenge(string challengeId, string otp)
        {
            var apiPath = "/account/mfa/challenges";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "challengeId", challengeId },
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// List the factors available on the account to be used as a MFA challange.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.listMFAFactors` instead.")]
        public UniTask<Models.MfaFactors> ListMfaFactors()
        {
            var apiPath = "/account/mfa/factors";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MfaFactors Convert(Dictionary<string, object> it) =>
                Models.MfaFactors.From(map: it);

            return _client.Call<Models.MfaFactors>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// List the factors available on the account to be used as a MFA challange.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaFactors> ListMFAFactors()
        {
            var apiPath = "/account/mfa/factors";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MfaFactors Convert(Dictionary<string, object> it) =>
                Models.MfaFactors.From(map: it);

            return _client.Call<Models.MfaFactors>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get recovery codes that can be used as backup for MFA flow. Before getting
        /// codes, they must be generated using
        /// [createMfaRecoveryCodes](/docs/references/cloud/client-web/account#createMfaRecoveryCodes)
        /// method. An OTP challenge is required to read recovery codes.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.getMFARecoveryCodes` instead.")]
        public UniTask<Models.MfaRecoveryCodes> GetMfaRecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get recovery codes that can be used as backup for MFA flow. Before getting
        /// codes, they must be generated using
        /// [createMfaRecoveryCodes](/docs/references/cloud/client-web/account#createMfaRecoveryCodes)
        /// method. An OTP challenge is required to read recovery codes.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaRecoveryCodes> GetMFARecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Generate recovery codes as backup for MFA flow. It's recommended to
        /// generate and show then immediately after user successfully adds their
        /// authehticator. Recovery codes can be used as a MFA verification type in
        /// [createMfaChallenge](/docs/references/cloud/client-web/account#createMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.createMFARecoveryCodes` instead.")]
        public UniTask<Models.MfaRecoveryCodes> CreateMfaRecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Generate recovery codes as backup for MFA flow. It's recommended to
        /// generate and show then immediately after user successfully adds their
        /// authehticator. Recovery codes can be used as a MFA verification type in
        /// [createMfaChallenge](/docs/references/cloud/client-web/account#createMfaChallenge)
        /// method.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaRecoveryCodes> CreateMFARecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Regenerate recovery codes that can be used as backup for MFA flow. Before
        /// regenerating codes, they must be first generated using
        /// [createMfaRecoveryCodes](/docs/references/cloud/client-web/account#createMfaRecoveryCodes)
        /// method. An OTP challenge is required to regenreate recovery codes.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.updateMFARecoveryCodes` instead.")]
        public UniTask<Models.MfaRecoveryCodes> UpdateMfaRecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Regenerate recovery codes that can be used as backup for MFA flow. Before
        /// regenerating codes, they must be first generated using
        /// [createMfaRecoveryCodes](/docs/references/cloud/client-web/account#createMfaRecoveryCodes)
        /// method. An OTP challenge is required to regenreate recovery codes.
        /// </para>
        /// </summary>
        public UniTask<Models.MfaRecoveryCodes> UpdateMFARecoveryCodes()
        {
            var apiPath = "/account/mfa/recovery-codes";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MfaRecoveryCodes Convert(Dictionary<string, object> it) =>
                Models.MfaRecoveryCodes.From(map: it);

            return _client.Call<Models.MfaRecoveryCodes>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update currently logged in user account name.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdateName(string name)
        {
            var apiPath = "/account/name";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the list of verified passkeys registered by the currently logged in
        /// user.
        /// </para>
        /// </summary>
        public UniTask<Models.PasskeyList> ListPasskeys(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/account/passkeys";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.PasskeyList Convert(Dictionary<string, object> it) =>
                Models.PasskeyList.From(map: it);

            return _client.Call<Models.PasskeyList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Start registering a passkey for the currently logged in user. The session
        /// must have signed in or completed an MFA challenge within the last 10
        /// minutes. Pass the returned `publicKey` options to
        /// `navigator.credentials.create()`, then complete the registration with
        /// [Update passkey
        /// verification](/docs/references/cloud/client-web/account#updatePasskeyVerification).
        /// The passkey stays pending until verified, and the challenge expires after 5
        /// minutes.
        /// </para>
        /// </summary>
        public UniTask<Models.PasskeyChallenge> CreatePasskey(string? passkeyId = null, string? name = null)
        {
            var apiPath = "/account/passkeys";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "passkeyId", passkeyId },
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PasskeyChallenge Convert(Dictionary<string, object> it) =>
                Models.PasskeyChallenge.From(map: it);

            return _client.Call<Models.PasskeyChallenge>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get a verified passkey of the currently logged in user by its unique ID.
        /// </para>
        /// </summary>
        public UniTask<Models.Passkey> GetPasskey(string passkeyId)
        {
            if (passkeyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"passkeyId\"");
            }

            var apiPath = "/account/passkeys/{passkeyId}"
                .Replace("{passkeyId}", Client.EncodePath(passkeyId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Passkey Convert(Dictionary<string, object> it) =>
                Models.Passkey.From(map: it);

            return _client.Call<Models.Passkey>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Rename a passkey of the currently logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.Passkey> UpdatePasskey(string passkeyId, string name)
        {
            if (passkeyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"passkeyId\"");
            }

            var apiPath = "/account/passkeys/{passkeyId}"
                .Replace("{passkeyId}", Client.EncodePath(passkeyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Passkey Convert(Dictionary<string, object> it) =>
                Models.Passkey.From(map: it);

            return _client.Call<Models.Passkey>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete a passkey from the currently logged in user. The passkey can no
        /// longer be used to sign in, although it may remain stored on the user's
        /// device. The session must have signed in or completed an MFA challenge
        /// within the last 10 minutes.
        /// </para>
        /// </summary>
        public UniTask<object> DeletePasskey(string passkeyId)
        {
            if (passkeyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"passkeyId\"");
            }

            var apiPath = "/account/passkeys/{passkeyId}"
                .Replace("{passkeyId}", Client.EncodePath(passkeyId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Complete a passkey registration started with [Create
        /// passkey](/docs/references/cloud/client-web/account#createPasskey). Pass the
        /// JSON form of the credential returned by `navigator.credentials.create()`,
        /// for example `credential.toJSON()`. Each registration can be verified once;
        /// a failed attempt requires starting it again.
        /// </para>
        /// </summary>
        public UniTask<Models.Passkey> UpdatePasskeyVerification(string passkeyId, object credential)
        {
            if (passkeyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"passkeyId\"");
            }

            var apiPath = "/account/passkeys/{passkeyId}/verification"
                .Replace("{passkeyId}", Client.EncodePath(passkeyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "credential", credential }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Passkey Convert(Dictionary<string, object> it) =>
                Models.Passkey.From(map: it);

            return _client.Call<Models.Passkey>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update currently logged in user password. For validation, user is required
        /// to pass in the new password, and the old password. For users created with
        /// OAuth, Team Invites and Magic URL, oldPassword is optional.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdatePassword(string password, string? oldPassword = null)
        {
            var apiPath = "/account/password";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "password", password },
                { "oldPassword", oldPassword }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update the currently logged in user's phone number. After updating the
        /// phone number, the phone verification status will be reset. A confirmation
        /// SMS is not sent automatically, however you can use the [POST
        /// /account/verification/phone](https://appwrite.io/docs/references/cloud/client-web/account#createPhoneVerification)
        /// endpoint to send a confirmation SMS.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdatePhone(string phone, string password)
        {
            var apiPath = "/account/phone";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "phone", phone },
                { "password", password }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the preferences as a key-value object for the currently logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.Preferences> GetPrefs()
        {
            var apiPath = "/account/prefs";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Preferences Convert(Dictionary<string, object> it) =>
                Models.Preferences.From(map: it);

            return _client.Call<Models.Preferences>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update currently logged in user account preferences. The object you pass is
        /// stored as is, and replaces any previous value. The maximum allowed prefs
        /// size is 64kB and throws error if exceeded.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdatePrefs(object prefs)
        {
            var apiPath = "/account/prefs";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "prefs", prefs }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Sends the user an email with a temporary secret key for password reset.
        /// When the user clicks the confirmation link he is redirected back to your
        /// app password reset URL with the secret key and email address values
        /// attached to the URL query string. Use the query string params to submit a
        /// request to the [PUT
        /// /account/recovery](https://appwrite.io/docs/references/cloud/client-web/account#updateRecovery)
        /// endpoint to complete the process. The verification link sent to the user's
        /// email address is valid for 1 hour.
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateRecovery(string email, string url)
        {
            var apiPath = "/account/recovery";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "email", email },
                { "url", url }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user account password reset. Both the
        /// **userId** and **secret** arguments will be passed as query parameters to
        /// the redirect URL you have provided when sending your request to the [POST
        /// /account/recovery](https://appwrite.io/docs/references/cloud/client-web/account#createRecovery)
        /// endpoint.
        /// 
        /// Please note that in order to avoid a [Redirect
        /// Attack](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Unvalidated_Redirects_and_Forwards_Cheat_Sheet.md)
        /// the only valid redirect URLs are the ones from domains you have set when
        /// adding your platforms in the console interface.
        /// 
        /// The new password must satisfy the project's enabled password policies,
        /// including custom deny lists. Dictionary entries match the entire password
        /// case-sensitively; personal-data terms match substrings case-insensitively.
        /// Personal-data validation runs after token verification against the
        /// recovered user's ID, name, email, and phone, closing the previous recovery
        /// gap for profile-based checks. A rejected password leaves the existing
        /// credentials unchanged and the recovery token usable.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> UpdateRecovery(string userId, string secret, string password)
        {
            var apiPath = "/account/recovery";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret },
                { "password", password }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to send a 6-digit password recovery code to the user's
        /// email address. Unlike
        /// [createRecovery](https://appwrite.io/docs/references/cloud/client-web/account#createRecovery),
        /// this method requires no redirect URL, which makes it suitable for mobile
        /// and desktop apps that cannot host a recovery page. Learn more about how to
        /// [complete the recovery
        /// process](https://appwrite.io/docs/references/cloud/client-web/account#updateRecoveryOTP).
        /// The code sent to the user's email address is valid for 15 minutes.
        /// 
        /// Enable the **phrase** parameter to include a randomly generated security
        /// phrase in both the email and the response. Showing that phrase in your app
        /// lets the user confirm the email genuinely came from your request, which
        /// helps protect against phishing.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateRecoveryOTP(string email, bool? phrase = null)
        {
            var apiPath = "/account/recovery/otp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "email", email },
                { "phrase", phrase }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user password recovery process using the
        /// 6-digit code that was emailed by
        /// [createRecoveryOTP](https://appwrite.io/docs/references/cloud/client-web/account#createRecoveryOTP).
        /// Pass the token's `$id` that createRecoveryOTP returned as **tokenId**,
        /// along with the **secret** code from the email and the new **password** to
        /// set. If confirmed, this route will return a 200 status code, the code is
        /// consumed and the user's password is updated.
        /// 
        /// The new password must satisfy the project's enabled password policies,
        /// including custom deny lists. Dictionary entries match the entire password
        /// case-sensitively; personal-data terms match substrings case-insensitively.
        /// Personal-data validation runs after token verification against the
        /// recovered user's ID, name, email, and phone, closing the previous recovery
        /// gap for profile-based checks. A rejected password leaves the existing
        /// credentials unchanged and the recovery token usable.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> UpdateRecoveryOTP(string tokenId, string secret, string password)
        {
            var apiPath = "/account/recovery/otp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "tokenId", tokenId },
                { "secret", secret },
                { "password", password }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Get the list of active sessions across different devices for the currently
        /// logged in user.
        /// </para>
        /// </summary>
        public UniTask<Models.SessionList> ListSessions(bool? total = null)
        {
            var apiPath = "/account/sessions";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SessionList Convert(Dictionary<string, object> it) =>
                Models.SessionList.From(map: it);

            return _client.Call<Models.SessionList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete all sessions from the user account and remove any sessions cookies
        /// from the end client. Pass `current` as false to keep the session making the
        /// request and sign out of every other session.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteSessions(bool? current = null)
        {
            var apiPath = "/account/sessions";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "current", current }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to allow a new user to register an anonymous account in
        /// your project. This route will also create a new session for the user. To
        /// allow the new user to convert an anonymous account to a normal account, you
        /// need to update its [email and
        /// password](https://appwrite.io/docs/references/cloud/client-web/account#updateEmail)
        /// or create an [OAuth2
        /// session](https://appwrite.io/docs/references/cloud/client-web/account#CreateOAuth2Session).
        /// </para>
        /// </summary>
        public UniTask<Models.Session> CreateAnonymousSession()
        {
            var apiPath = "/account/sessions/anonymous";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Allow the user to login into their account by providing a valid email and
        /// password combination. This route will create a new session for the user.
        /// Use the optional `duration` parameter to create a shorter session, for
        /// example when the user doesn't choose "remember me". It must be at least 60
        /// seconds and cannot exceed the project maximum session length.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// </para>
        /// </summary>
        public UniTask<Models.Session> CreateEmailPasswordSession(string email, string password, long? duration = null)
        {
            var apiPath = "/account/sessions/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "email", email },
                { "password", password },
                { "duration", duration }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Allow the user to login to their account using an OpenID Connect ID token
        /// obtained natively from the OAuth2 provider, for example via Google
        /// Credential Manager on Android or Sign in with Apple on iOS. No browser or
        /// redirect is involved: the ID token is verified against the provider's
        /// published signing keys and a session is created in a single request.
        /// 
        /// Native sign-in is switched on per provider with its nativeEnabled setting.
        /// It is independent of the browser-based flow's enabled setting, which has no
        /// effect on this endpoint. The token's audience must match the provider's
        /// configured client ID or one of its native client IDs; tokens issued for any
        /// other client ID are rejected. For Sign in with Apple, register your app's
        /// bundle ID as a native client ID. For Google, the web client ID used by
        /// Credential Manager is usually the configured client ID; add your Android
        /// and iOS client IDs as native client IDs if your app requests tokens for
        /// them.
        /// 
        /// Pass the raw nonce used when requesting the ID token so it can be validated
        /// against the token's nonce claim. When signing in with Apple, the nonce is
        /// required: hash it with SHA-256 before passing it to the Apple SDK, and send
        /// the raw value here - Apple tokens requested without a nonce are rejected.
        /// For Google the nonce is optional: it is validated whenever the token
        /// carries one, and ignored when the provider issued the token without one.
        /// Apple only returns the user's name on the first authorization, and never
        /// inside the ID token - capture it on the client and pass it via the name
        /// parameter.
        /// 
        /// If there is already an active session, the new session will be attached to
        /// the logged-in account. If there are no active sessions, the server will
        /// attempt to look for a user with the same email address as the verified
        /// email received from the provider and attach the new session to the existing
        /// user. If no matching user is found - the server will create a new user.
        /// 
        /// This flow does not return provider refresh tokens. You may pass an access
        /// token the provider handed your client, along with its lifetime, to store it
        /// on the session - but Appwrite cannot renew it once it expires. If your app
        /// needs long-lived access to provider APIs, use the browser-based OAuth2 flow
        /// instead.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Session> CreateIdTokenSession(Appwrite.Enums.IdTokenProvider provider, string idToken, string? nonce = null, string? accessToken = null, long? accessTokenExpiry = null, string? name = null)
        {
            var apiPath = "/account/sessions/id-token";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "provider", provider?.Value },
                { "idToken", idToken },
                { "nonce", nonce },
                { "accessToken", accessToken },
                { "accessTokenExpiry", accessTokenExpiry },
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Allow the user to login into their account by providing the username and
        /// password they use in the project's LDAP directory. The directory verifies
        /// the password; on the first sign-in an account is created from the directory
        /// entry, and on later sign-ins the name, email and phone follow the
        /// directory. This endpoint requires LDAP to be configured and enabled for the
        /// project. A user is limited to 10 active sessions at a time by default.
        /// [Learn more about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// </para>
        /// </summary>
        public UniTask<Models.Session> CreateLDAPSession(string username, string password, long? duration = null)
        {
            var apiPath = "/account/sessions/ldap";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "username", username },
                { "password", password },
                { "duration", duration }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to create a session from token. Provide the **tokenId**
        /// and **secret** parameters from authentication flows initiated by token
        /// creation: the token's `$id` from email and phone token creation, or the
        /// `tokenId` and `secret` query parameters a magic URL or OAuth2 token
        /// redirect adds. A secret only works with its own token. **tokenId** replaces
        /// the earlier **userId** parameter, which the API still accepts in its place.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.6.0. Please use `Account.createSession` instead.")]
        public UniTask<Models.Session> UpdateMagicURLSession(string userId, string secret)
        {
            var apiPath = "/account/sessions/magic-url";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Allow the user to login to their account using the OAuth2 provider of their
        /// choice. Each OAuth2 provider should be enabled from the Appwrite console
        /// first. Use the success and failure arguments to provide a redirect URL's
        /// back to your app when login is completed.
        /// 
        /// If there is already an active session, the new session will be attached to
        /// the logged-in account. If there are no active sessions, the server will
        /// attempt to look for a user with the same email address as the email
        /// received from the OAuth2 provider and attach the new session to the
        /// existing user. If no matching user is found - the server will create a new
        /// user.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// 
        /// </para>
        /// </summary>
#if UNITY_EDITOR || UNITY_IOS || UNITY_ANDROID || UNITY_WEBGL
        public async UniTask CreateOAuth2Session(Appwrite.Enums.OAuthProvider provider, string? success = null, string? failure = null, List<string>? scopes = null, string? state = null)
        {
            var apiPath = "/account/sessions/oauth2/{provider}"
                .Replace("{provider}", Client.EncodePath(provider.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "success", success },
                { "failure", failure },
                { "scopes", scopes },
                { "state", state }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "text/html" }
            };



            var project = _client.Config.GetValueOrDefault("project");
            apiParameters["project"] = project;

            var queryString = apiParameters.ToQueryString();
            var authUrl = $"{_client.Endpoint}{apiPath}?{queryString}";

            var callbackUri = await WebAuthComponent.Authenticate(authUrl);
            
            var query = callbackUri.Query.FromQueryString();
            var secret = query.GetValueOrDefault("secret");
            var key = query.GetValueOrDefault("key");
            var callbackDomain = query.GetValueOrDefault("domain"); // Get domain from callback

            if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(key))
            {
                var error = query.GetValueOrDefault("error") ?? "Unknown error";
                throw new AppwriteException($"Failed to get authentication credentials from callback. Error: {error}");
            }

            // Use domain from callback if available, otherwise fallback to endpoint host
            var domain = !string.IsNullOrEmpty(callbackDomain) ? callbackDomain : new Uri(_client.Endpoint).Host;
            var parsedDomain = domain.StartsWith(".") ? domain.Substring(1) : domain;
            // Create a Set-Cookie header format and parse it
            // This ensures consistent cookie processing with server responses
            var setCookieHeader = $"{key}={secret}; Path=/; Domain={parsedDomain}; Secure; HttpOnly; Max-Age={30 * 24 * 60 * 60}";
            Debug.Log($"Setting session cookie for domain: {parsedDomain}");
            _client.CookieContainer.ParseSetCookieHeader(setCookieHeader, parsedDomain);

#if UNITY_EDITOR
            Debug.LogWarning("[Appwrite] OAuth authorization in Editor: you can open and authorize, but cookies cannot be obtained. The session will not be set.");
#endif

        }
#else
        public UniTask CreateOAuth2Session(Appwrite.Enums.OAuthProvider provider, string? success = null, string? failure = null, List<string>? scopes = null, string? state = null)
        {
            Debug.LogWarning("[Appwrite] OAuth2 authorization is not supported on this platform. Available only in Editor, WebGL, iOS or Android.");
            return UniTask.CompletedTask;
        }
#endif
        /// <summary>
        /// <para>
        /// Use this endpoint to create a session from token. Provide the **tokenId**
        /// and **secret** parameters from authentication flows initiated by token
        /// creation: the token's `$id` from email and phone token creation, or the
        /// `tokenId` and `secret` query parameters a magic URL or OAuth2 token
        /// redirect adds. A secret only works with its own token. **tokenId** replaces
        /// the earlier **userId** parameter, which the API still accepts in its place.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.6.0. Please use `Account.createSession` instead.")]
        public UniTask<Models.Session> UpdatePhoneSession(string userId, string secret)
        {
            var apiPath = "/account/sessions/phone";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to create a session from token. Provide the **tokenId**
        /// and **secret** parameters from authentication flows initiated by token
        /// creation: the token's `$id` from email and phone token creation, or the
        /// `tokenId` and `secret` query parameters a magic URL or OAuth2 token
        /// redirect adds. A secret only works with its own token. **tokenId** replaces
        /// the earlier **userId** parameter, which the API still accepts in its place.
        /// </para>
        /// </summary>
        public UniTask<Models.Session> CreateSession(string tokenId, string secret)
        {
            var apiPath = "/account/sessions/token";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "tokenId", tokenId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to get a logged in user's session using a Session ID.
        /// Inputting 'current' will return the current session being used.
        /// </para>
        /// </summary>
        public UniTask<Models.Session> GetSession(string sessionId)
        {
            if (sessionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sessionId\"");
            }

            var apiPath = "/account/sessions/{sessionId}"
                .Replace("{sessionId}", Client.EncodePath(sessionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to extend a session's length. Extending a session is
        /// useful when session expiry is short. If the session was created using an
        /// OAuth provider, this endpoint refreshes the access token from the provider.
        /// </para>
        /// </summary>
        public UniTask<Models.Session> UpdateSession(string sessionId)
        {
            if (sessionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sessionId\"");
            }

            var apiPath = "/account/sessions/{sessionId}"
                .Replace("{sessionId}", Client.EncodePath(sessionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Session Convert(Dictionary<string, object> it) =>
                Models.Session.From(map: it);

            return _client.Call<Models.Session>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Logout the user. Use 'current' as the session ID to logout on this device,
        /// use a session ID to logout on another device. If you're looking to logout
        /// the user on all devices, use [Delete
        /// Sessions](https://appwrite.io/docs/references/cloud/client-web/account#deleteSessions)
        /// instead.
        /// </para>
        /// </summary>
        public UniTask<object> DeleteSession(string sessionId)
        {
            if (sessionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sessionId\"");
            }

            var apiPath = "/account/sessions/{sessionId}"
                .Replace("{sessionId}", Client.EncodePath(sessionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Block the currently logged in user account. Behind the scene, the user
        /// record is not deleted but permanently blocked from any access. To
        /// completely delete a user, use the Users API instead.
        /// </para>
        /// </summary>
        public UniTask<Models.User> UpdateStatus()
        {
            var apiPath = "/account/status";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.User Convert(Dictionary<string, object> it) =>
                Models.User.From(map: it);

            return _client.Call<Models.User>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to register a device for push notifications. Provide a
        /// target ID (custom or generated using ID.unique()), a device identifier
        /// (usually a device token), and optionally specify which provider should send
        /// notifications to this target. The target is automatically linked to the
        /// current session and includes device information like brand and model. A
        /// session holds one push target per provider, so if one already exists this
        /// endpoint updates and returns that target instead of creating a second one,
        /// and a device that rotates its token is never notified twice.
        /// </para>
        /// </summary>
        public UniTask<Models.Target> CreatePushTarget(string targetId, string identifier, string? providerId = null, string? bundleId = null, string? environment = null)
        {
            var apiPath = "/account/targets/push";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "targetId", targetId },
                { "identifier", identifier },
                { "providerId", providerId },
                { "bundleId", bundleId },
                { "environment", environment }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Target Convert(Dictionary<string, object> it) =>
                Models.Target.From(map: it);

            return _client.Call<Models.Target>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Update the currently logged in user's push notification target. You can
        /// modify the target's identifier (device token) and provider ID (token,
        /// email, phone etc.). The target must exist and belong to the current user.
        /// If you change the provider ID, notifications will be sent through the new
        /// messaging provider instead.
        /// </para>
        /// </summary>
        public UniTask<Models.Target> UpdatePushTarget(string targetId, string identifier, string? bundleId = null, string? environment = null)
        {
            if (targetId == "")
            {
                throw new AppwriteException("Missing required parameter: \"targetId\"");
            }

            var apiPath = "/account/targets/{targetId}/push"
                .Replace("{targetId}", Client.EncodePath(targetId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "identifier", identifier },
                { "bundleId", bundleId },
                { "environment", environment }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Target Convert(Dictionary<string, object> it) =>
                Models.Target.From(map: it);

            return _client.Call<Models.Target>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Delete a push notification target for the currently logged in user. After
        /// deletion, the device will no longer receive push notifications. The target
        /// must exist and belong to the current user.
        /// </para>
        /// </summary>
        public UniTask<object> DeletePushTarget(string targetId)
        {
            if (targetId == "")
            {
                throw new AppwriteException("Missing required parameter: \"targetId\"");
            }

            var apiPath = "/account/targets/{targetId}/push"
                .Replace("{targetId}", Client.EncodePath(targetId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <summary>
        /// <para>
        /// Sends the user an email with a secret key for creating a session. If the
        /// email address has never been used, a **new account is created** using the
        /// provided `userId`, or a random ID when it is omitted. Otherwise, the
        /// existing account keeps its own ID, and the response doesn't reveal whether
        /// the address has an account. Then, the user will receive an email with the
        /// one-time password. Pass the returned token's `$id` as **tokenId**, with the
        /// secret, in a request to the [POST
        /// /v1/account/sessions/token](https://appwrite.io/docs/references/cloud/client-web/account#createSession)
        /// endpoint to complete the login process. The secret sent to the user's email
        /// is valid for 15 minutes.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateEmailToken(string userId, string email, bool? phrase = null)
        {
            var apiPath = "/account/tokens/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "email", email },
                { "phrase", phrase }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Sends the user an email with a secret key for creating a session. If the
        /// email address has never been used, a new user is created with the provided
        /// `userId`, or a random ID when it is omitted. Otherwise, the existing
        /// account keeps its own ID, and the response doesn't reveal whether the
        /// address has an account. When the user clicks the link in the email, the
        /// user is redirected back to the URL you provided with the `tokenId` and
        /// `secret` values attached to the URL query string. Pass them as **tokenId**
        /// and **secret** to submit a request to the [POST
        /// /v1/account/sessions/token](https://appwrite.io/docs/references/cloud/client-web/account#createSession)
        /// endpoint to complete the login process. The link sent to the user's email
        /// address is valid for 1 hour.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateMagicURLToken(string userId, string email, string? url = null, bool? phrase = null)
        {
            var apiPath = "/account/tokens/magic-url";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "email", email },
                { "url", url },
                { "phrase", phrase }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Allow the user to login to their account using the OAuth2 provider of their
        /// choice. Each OAuth2 provider should be enabled from the Appwrite console
        /// first. Use the success and failure arguments to provide a redirect URL's
        /// back to your app when login is completed. 
        /// 
        /// If authentication succeeds, `userId` and `secret` of a token will be
        /// appended to the success URL as query parameters. These can be used to
        /// create a new session using the [Create
        /// session](https://appwrite.io/docs/references/cloud/client-web/account#createSession)
        /// endpoint.
        /// 
        /// If there is already an active session, the OAuth2 identity is attached to
        /// the logged-in account and that session stays active until the token is
        /// exchanged for a new one.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// </para>
        /// </summary>
#if UNITY_EDITOR || UNITY_IOS || UNITY_ANDROID || UNITY_WEBGL
        public async UniTask CreateOAuth2Token(Appwrite.Enums.OAuthProvider provider, string? success = null, string? failure = null, List<string>? scopes = null, string? state = null)
        {
            var apiPath = "/account/tokens/oauth2/{provider}"
                .Replace("{provider}", Client.EncodePath(provider.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "success", success },
                { "failure", failure },
                { "scopes", scopes },
                { "state", state }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "text/html" }
            };



            var project = _client.Config.GetValueOrDefault("project");
            apiParameters["project"] = project;

            var queryString = apiParameters.ToQueryString();
            var authUrl = $"{_client.Endpoint}{apiPath}?{queryString}";

            var callbackUri = await WebAuthComponent.Authenticate(authUrl);
            
            var query = callbackUri.Query.FromQueryString();
            var secret = query.GetValueOrDefault("secret");
            var key = query.GetValueOrDefault("key");
            var callbackDomain = query.GetValueOrDefault("domain"); // Get domain from callback

            if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(key))
            {
                var error = query.GetValueOrDefault("error") ?? "Unknown error";
                throw new AppwriteException($"Failed to get authentication credentials from callback. Error: {error}");
            }

            // Use domain from callback if available, otherwise fallback to endpoint host
            var domain = !string.IsNullOrEmpty(callbackDomain) ? callbackDomain : new Uri(_client.Endpoint).Host;
            var parsedDomain = domain.StartsWith(".") ? domain.Substring(1) : domain;
            // Create a Set-Cookie header format and parse it
            // This ensures consistent cookie processing with server responses
            var setCookieHeader = $"{key}={secret}; Path=/; Domain={parsedDomain}; Secure; HttpOnly; Max-Age={30 * 24 * 60 * 60}";
            Debug.Log($"Setting session cookie for domain: {parsedDomain}");
            _client.CookieContainer.ParseSetCookieHeader(setCookieHeader, parsedDomain);

#if UNITY_EDITOR
            Debug.LogWarning("[Appwrite] OAuth authorization in Editor: you can open and authorize, but cookies cannot be obtained. The session will not be set.");
#endif

        }
#else
        public UniTask CreateOAuth2Token(Appwrite.Enums.OAuthProvider provider, string? success = null, string? failure = null, List<string>? scopes = null, string? state = null)
        {
            Debug.LogWarning("[Appwrite] OAuth2 authorization is not supported on this platform. Available only in Editor, WebGL, iOS or Android.");
            return UniTask.CompletedTask;
        }
#endif
        /// <summary>
        /// <para>
        /// Start signing in with a passkey. No email or user ID is needed: pass the
        /// returned `publicKey` options to `navigator.credentials.get()` and the user
        /// picks one of their passkeys. Then call [Update passkey
        /// token](/docs/references/cloud/client-web/account#updatePasskeyToken) with
        /// the credential to receive a token, and exchange it with [Create
        /// session](/docs/references/cloud/client-web/account#createSession). The
        /// challenge expires after 5 minutes.
        /// </para>
        /// </summary>
        public UniTask<Models.PasskeyChallenge> CreatePasskeyToken()
        {
            var apiPath = "/account/tokens/passkey";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PasskeyChallenge Convert(Dictionary<string, object> it) =>
                Models.PasskeyChallenge.From(map: it);

            return _client.Call<Models.PasskeyChallenge>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Complete a passkey sign-in started with [Create passkey
        /// token](/docs/references/cloud/client-web/account#createPasskeyToken). Pass
        /// the challenge ID and the JSON form of the credential returned by
        /// `navigator.credentials.get()`, for example `credential.toJSON()`. The
        /// returned token includes its secret and expires after 1 minute: exchange it
        /// for a session with [Create
        /// session](/docs/references/cloud/client-web/account#createSession). Passkeys
        /// require user verification, so the session also satisfies MFA. Each
        /// challenge can only be used once.
        /// </para>
        /// </summary>
        public UniTask<Models.TokenSecret> UpdatePasskeyToken(string challengeId, object credential)
        {
            var apiPath = "/account/tokens/passkey";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "challengeId", challengeId },
                { "credential", credential }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.TokenSecret Convert(Dictionary<string, object> it) =>
                Models.TokenSecret.From(map: it);

            return _client.Call<Models.TokenSecret>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Sends the user an SMS with a secret key for creating a session. If the
        /// phone number has never been used, a new user is created with the provided
        /// `userId`, or a random ID when it is omitted. Otherwise, the existing
        /// account keeps its own ID, and the response doesn't reveal whether the
        /// number has an account. Pass the returned token's `$id` as **tokenId**, with
        /// the secret, in a request to the [POST
        /// /v1/account/sessions/token](https://appwrite.io/docs/references/cloud/client-web/account#createSession)
        /// endpoint to complete the login process. The secret sent to the user's phone
        /// is valid for 15 minutes.
        /// 
        /// A user is limited to 10 active sessions at a time by default. [Learn more
        /// about session
        /// limits](https://appwrite.io/docs/authentication-security#limits).
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreatePhoneToken(string userId, string phone)
        {
            var apiPath = "/account/tokens/phone";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "phone", phone }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to send a verification message to your user email address
        /// to confirm they are the valid owners of that address. Both the **userId**
        /// and **secret** arguments will be passed as query parameters to the URL you
        /// have provided to be attached to the verification email. The provided URL
        /// should redirect the user back to your app and allow you to complete the
        /// verification process by verifying both the **userId** and **secret**
        /// parameters. Learn more about how to [complete the verification
        /// process](https://appwrite.io/docs/references/cloud/client-web/account#updateVerification).
        /// The verification link sent to the user's email address is valid for 7 days.
        /// 
        /// Please note that in order to avoid a [Redirect
        /// Attack](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Unvalidated_Redirects_and_Forwards_Cheat_Sheet.md),
        /// the only valid redirect URLs are the ones from domains you have set when
        /// adding your platforms in the console interface.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateEmailVerification(string url)
        {
            var apiPath = "/account/verifications/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to send a verification message to your user email address
        /// to confirm they are the valid owners of that address. Both the **userId**
        /// and **secret** arguments will be passed as query parameters to the URL you
        /// have provided to be attached to the verification email. The provided URL
        /// should redirect the user back to your app and allow you to complete the
        /// verification process by verifying both the **userId** and **secret**
        /// parameters. Learn more about how to [complete the verification
        /// process](https://appwrite.io/docs/references/cloud/client-web/account#updateVerification).
        /// The verification link sent to the user's email address is valid for 7 days.
        /// 
        /// Please note that in order to avoid a [Redirect
        /// Attack](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Unvalidated_Redirects_and_Forwards_Cheat_Sheet.md),
        /// the only valid redirect URLs are the ones from domains you have set when
        /// adding your platforms in the console interface.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.createEmailVerification` instead.")]
        public UniTask<Models.Token> CreateVerification(string url)
        {
            var apiPath = "/account/verifications/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user email verification process. Use both
        /// the **userId** and **secret** parameters that were attached to your app URL
        /// to verify the user email ownership. If confirmed this route will return a
        /// 200 status code.
        /// </para>
        /// </summary>
        public UniTask<Models.Token> UpdateEmailVerification(string userId, string secret)
        {
            var apiPath = "/account/verifications/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user email verification process. Use both
        /// the **userId** and **secret** parameters that were attached to your app URL
        /// to verify the user email ownership. If confirmed this route will return a
        /// 200 status code.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Account.updateEmailVerification` instead.")]
        public UniTask<Models.Token> UpdateVerification(string userId, string secret)
        {
            var apiPath = "/account/verifications/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to send a 6-digit verification code to the currently
        /// logged in user's email address. Unlike
        /// [createEmailVerification](https://appwrite.io/docs/references/cloud/client-web/account#createEmailVerification),
        /// this method requires no redirect URL, which makes it suitable for mobile
        /// and desktop apps that cannot host a verification page. Learn more about how
        /// to [complete the verification
        /// process](https://appwrite.io/docs/references/cloud/client-web/account#updateEmailVerificationOTP).
        /// The code sent to the user's email address is valid for 15 minutes.
        /// 
        /// Enable the **phrase** parameter to include a randomly generated security
        /// phrase in both the email and the response. Showing that phrase in your app
        /// lets the user confirm the email genuinely came from your request, which
        /// helps protect against phishing.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreateEmailVerificationOTP(bool? phrase = null)
        {
            var apiPath = "/account/verifications/email/otp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "phrase", phrase }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user email verification process using the
        /// 6-digit code that was emailed by
        /// [createEmailVerificationOTP](https://appwrite.io/docs/references/cloud/client-web/account#createEmailVerificationOTP).
        /// Pass the **userId** of the user being verified along with the **secret**
        /// code from the email. If confirmed, this route will return a 200 status code
        /// and the code is consumed.
        /// 
        /// </para>
        /// </summary>
        public UniTask<Models.Token> UpdateEmailVerificationOTP(string userId, string secret)
        {
            var apiPath = "/account/verifications/email/otp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to send a verification SMS to the currently logged in
        /// user. This endpoint is meant for use after updating a user's phone number
        /// using the
        /// [accountUpdatePhone](https://appwrite.io/docs/references/cloud/client-web/account#updatePhone)
        /// endpoint. Learn more about how to [complete the verification
        /// process](https://appwrite.io/docs/references/cloud/client-web/account#updatePhoneVerification).
        /// The verification code sent to the user's phone number is valid for 15
        /// minutes.
        /// </para>
        /// </summary>
        public UniTask<Models.Token> CreatePhoneVerification()
        {
            var apiPath = "/account/verifications/phone";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <summary>
        /// <para>
        /// Use this endpoint to complete the user phone verification process. Use the
        /// **userId** and **secret** that were sent to your user's phone number to
        /// verify the user email ownership. If confirmed this route will return a 200
        /// status code.
        /// </para>
        /// </summary>
        public UniTask<Models.Token> UpdatePhoneVerification(string userId, string secret)
        {
            var apiPath = "/account/verifications/phone";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Token Convert(Dictionary<string, object> it) =>
                Models.Token.From(map: it);

            return _client.Call<Models.Token>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
#endif
