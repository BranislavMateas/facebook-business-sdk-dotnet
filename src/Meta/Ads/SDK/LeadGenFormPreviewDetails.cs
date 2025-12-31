/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * This source code is licensed under the license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Meta.Ads.SDK.Interfaces;
using Meta.Ads.SDK.Utilities;

namespace Meta.Ads.SDK
{
    /// <summary>
    /// This class is auto-generated.
    ///
    /// For any issues or feature requests related to this class, please let us know
    /// on github and we'll fix in our codegen framework. We'll not be able to accept
    /// pull request for this class.
    /// </summary>
    public class LeadGenFormPreviewDetails : APINode
    {
        [JsonProperty("book_on_website_text")]
        public string? BookOnWebsiteText { get; set; }

        [JsonProperty("call_business_text")]
        public string? CallBusinessText { get; set; }

        [JsonProperty("call_to_action_title")]
        public string? CallToActionTitle { get; set; }

        [JsonProperty("chat_on_messenger_text")]
        public string? ChatOnMessengerText { get; set; }

        [JsonProperty("chat_on_whatsapp_text")]
        public string? ChatOnWhatsappText { get; set; }

        [JsonProperty("contact_information_text")]
        public string? ContactInformationText { get; set; }

        [JsonProperty("creatives_overview_default_text")]
        public string? CreativesOverviewDefaultText { get; set; }

        [JsonProperty("custom_disclaimer_editor_state")]
        public string? CustomDisclaimerEditorState { get; set; }

        [JsonProperty("custom_disclaimer_title")]
        public string? CustomDisclaimerTitle { get; set; }

        [JsonProperty("data_privacy_policy_setting_description")]
        public string? DataPrivacyPolicySettingDescription { get; set; }

        [JsonProperty("default_appointment_scheduling_inline_context")]
        public string? DefaultAppointmentSchedulingInlineContext { get; set; }

        [JsonProperty("default_disqualified_end_component")]
        public Object? DefaultDisqualifiedEndComponent { get; set; }

        [JsonProperty("default_thank_you_page")]
        public Object? DefaultThankYouPage { get; set; }

        [JsonProperty("disqualified_thank_you_card_transparency_info_text")]
        public string? DisqualifiedThankYouCardTransparencyInfoText { get; set; }

        [JsonProperty("edit_text")]
        public string? EditText { get; set; }

        [JsonProperty("email_inline_context_text")]
        public string? EmailInlineContextText { get; set; }

        [JsonProperty("email_messenger_push_opt_in_disclaimer")]
        public string? EmailMessengerPushOptInDisclaimer { get; set; }

        [JsonProperty("email_messenger_push_opt_in_transparency_text")]
        public string? EmailMessengerPushOptInTransparencyText { get; set; }

        [JsonProperty("form_clarity_description_content")]
        public string? FormClarityDescriptionContent { get; set; }

        [JsonProperty("form_clarity_description_title")]
        public string? FormClarityDescriptionTitle { get; set; }

        [JsonProperty("form_clarity_headline")]
        public string? FormClarityHeadline { get; set; }

        [JsonProperty("gated_content_locked_description")]
        public string? GatedContentLockedDescription { get; set; }

        [JsonProperty("gated_content_locked_headline")]
        public string? GatedContentLockedHeadline { get; set; }

        [JsonProperty("gated_content_unlocked_description")]
        public string? GatedContentUnlockedDescription { get; set; }

        [JsonProperty("gated_content_unlocked_headline")]
        public string? GatedContentUnlockedHeadline { get; set; }

        [JsonProperty("how_it_works_section_headers")]
        public List<Dictionary<string, string>>? HowItWorksSectionHeaders { get; set; }

        [JsonProperty("next_button_text")]
        public string? NextButtonText { get; set; }

        [JsonProperty("optional_question_text")]
        public string? OptionalQuestionText { get; set; }

        [JsonProperty("personal_info_text")]
        public string? PersonalInfoText { get; set; }

        [JsonProperty("phone_number_inline_context_text")]
        public string? PhoneNumberInlineContextText { get; set; }

        [JsonProperty("privacy_policy_link_text")]
        public string? PrivacyPolicyLinkText { get; set; }

        [JsonProperty("privacy_policy_link_text_for_optional_privacy_policy")]
        public string? PrivacyPolicyLinkTextForOptionalPrivacyPolicy { get; set; }

        [JsonProperty("privacy_policy_title_section_title_text")]
        public string? PrivacyPolicyTitleSectionTitleText { get; set; }

        [JsonProperty("privacy_setting_description")]
        public string? PrivacySettingDescription { get; set; }

        [JsonProperty("products_section_headers")]
        public List<Dictionary<string, string>>? ProductsSectionHeaders { get; set; }

        [JsonProperty("qualified_thank_you_card_transparency_info_text")]
        public string? QualifiedThankYouCardTransparencyInfoText { get; set; }

        [JsonProperty("redeem_promo_code_text")]
        public string? RedeemPromoCodeText { get; set; }

        [JsonProperty("return_to_facebook_text")]
        public string? ReturnToFacebookText { get; set; }

        [JsonProperty("review_your_info_text")]
        public string? ReviewYourInfoText { get; set; }

        [JsonProperty("secure_sharing_text")]
        public string? SecureSharingText { get; set; }

        [JsonProperty("secure_sharing_text_for_optional_privacy_policy")]
        public string? SecureSharingTextForOptionalPrivacyPolicy { get; set; }

        [JsonProperty("slide_to_submit_text")]
        public string? SlideToSubmitText { get; set; }

        [JsonProperty("social_proof_section_headers")]
        public List<Dictionary<string, string>>? SocialProofSectionHeaders { get; set; }

        [JsonProperty("submit_button_text")]
        public string? SubmitButtonText { get; set; }

        [JsonProperty("view_file_text")]
        public string? ViewFileText { get; set; }

        [JsonProperty("whats_app_opt_in_body")]
        public string? WhatsAppOptInBody { get; set; }

        [JsonProperty("whats_app_opt_in_title")]
        public string? WhatsAppOptInTitle { get; set; }

        public LeadGenFormPreviewDetails()
        {
        }

    }
}
