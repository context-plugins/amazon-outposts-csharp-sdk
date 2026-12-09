using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of ordering requirement. Indicates which check failed or passed. OUTPOST_ACTIVE_CHECK_ERROR - The Outpost must be in an active state. MAXIMUM_ALLOWED_ORDERS_CHECK_ERROR - The maximum number of allowed orders has been reached. VALID_ZIP_CODE_CHECK_ERROR - The site address must have a valid zip code. RACK_PHYSICAL_PROPERTIES_CHECK_ERROR - The rack physical properties do not meet requirements. OPERATING_ADDRESS_EXISTENCE_CHECK_ERROR - The site must have an operating address. SHIPPING_ADDRESS_EXISTENCE_CHECK_ERROR - The site must have a shipping address. COUNTRY_CODE_MISMATCH_CHECK_ERROR
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderingRequirementType>))]
public sealed class OrderingRequirementType : OpenStringEnum<OrderingRequirementType>
{
    private OrderingRequirementType(string value) : base(value)
    {
    }

    public static readonly OrderingRequirementType OutpostActiveCheckError = new("OUTPOST_ACTIVE_CHECK_ERROR");

    public static readonly OrderingRequirementType MaximumAllowedOrdersCheckError = new(
        "MAXIMUM_ALLOWED_ORDERS_CHECK_ERROR");

    public static readonly OrderingRequirementType ValidZipCodeCheckError = new("VALID_ZIP_CODE_CHECK_ERROR");

    public static readonly OrderingRequirementType RackPhysicalPropertiesCheckError = new(
        "RACK_PHYSICAL_PROPERTIES_CHECK_ERROR");

    public static readonly OrderingRequirementType OperatingAddressExistenceCheckError = new(
        "OPERATING_ADDRESS_EXISTENCE_CHECK_ERROR");

    public static readonly OrderingRequirementType ShippingAddressExistenceCheckError = new(
        "SHIPPING_ADDRESS_EXISTENCE_CHECK_ERROR");

    public static readonly OrderingRequirementType CountryCodeMismatchCheckError = new(
        "COUNTRY_CODE_MISMATCH_CHECK_ERROR");

    public static readonly OrderingRequirementType OutpostGenerationMismatchError = new(
        "OUTPOST_GENERATION_MISMATCH_ERROR");

    public static readonly OrderingRequirementType Unsupported = new("UNSUPPORTED");

    public static readonly OrderingRequirementType OutpostIdMissingOnQuoteError = new(
        "OUTPOST_ID_MISSING_ON_QUOTE_ERROR");

    public static readonly OrderingRequirementType EnterpriseSupportError = new("ENTERPRISE_SUPPORT_ERROR");

    public static readonly OrderingRequirementType ShippingAddressMissingContactNameError = new(
        "SHIPPING_ADDRESS_MISSING_CONTACT_NAME_ERROR");

    public static readonly OrderingRequirementType ShippingAddressMissingContactNumberError = new(
        "SHIPPING_ADDRESS_MISSING_CONTACT_NUMBER_ERROR");

    public static readonly OrderingRequirementType ShippingAddressMissingContactInfoError = new(
        "SHIPPING_ADDRESS_MISSING_CONTACT_INFO_ERROR");

    public static readonly OrderingRequirementType OutpostStateChangedError = new("OUTPOST_STATE_CHANGED_ERROR");

    public static readonly OrderingRequirementType OutpostNotFoundError = new("OUTPOST_NOT_FOUND_ERROR");

    public static readonly OrderingRequirementType OutpostRenewalRequiredError = new("OUTPOST_RENEWAL_REQUIRED_ERROR");

    public TResult Match<TResult>(Func<TResult> onOutpostActiveCheckError,
        Func<TResult> onMaximumAllowedOrdersCheckError,
        Func<TResult> onValidZipCodeCheckError,
        Func<TResult> onRackPhysicalPropertiesCheckError,
        Func<TResult> onOperatingAddressExistenceCheckError,
        Func<TResult> onShippingAddressExistenceCheckError,
        Func<TResult> onCountryCodeMismatchCheckError,
        Func<TResult> onOutpostGenerationMismatchError,
        Func<TResult> onUnsupported,
        Func<TResult> onOutpostIdMissingOnQuoteError,
        Func<TResult> onEnterpriseSupportError,
        Func<TResult> onShippingAddressMissingContactNameError,
        Func<TResult> onShippingAddressMissingContactNumberError,
        Func<TResult> onShippingAddressMissingContactInfoError,
        Func<TResult> onOutpostStateChangedError,
        Func<TResult> onOutpostNotFoundError,
        Func<TResult> onOutpostRenewalRequiredError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OutpostActiveCheckError => onOutpostActiveCheckError(),
            _ when this == MaximumAllowedOrdersCheckError => onMaximumAllowedOrdersCheckError(),
            _ when this == ValidZipCodeCheckError => onValidZipCodeCheckError(),
            _ when this == RackPhysicalPropertiesCheckError => onRackPhysicalPropertiesCheckError(),
            _ when this == OperatingAddressExistenceCheckError => onOperatingAddressExistenceCheckError(),
            _ when this == ShippingAddressExistenceCheckError => onShippingAddressExistenceCheckError(),
            _ when this == CountryCodeMismatchCheckError => onCountryCodeMismatchCheckError(),
            _ when this == OutpostGenerationMismatchError => onOutpostGenerationMismatchError(),
            _ when this == Unsupported => onUnsupported(),
            _ when this == OutpostIdMissingOnQuoteError => onOutpostIdMissingOnQuoteError(),
            _ when this == EnterpriseSupportError => onEnterpriseSupportError(),
            _ when this == ShippingAddressMissingContactNameError => onShippingAddressMissingContactNameError(),
            _ when this == ShippingAddressMissingContactNumberError => onShippingAddressMissingContactNumberError(),
            _ when this == ShippingAddressMissingContactInfoError => onShippingAddressMissingContactInfoError(),
            _ when this == OutpostStateChangedError => onOutpostStateChangedError(),
            _ when this == OutpostNotFoundError => onOutpostNotFoundError(),
            _ when this == OutpostRenewalRequiredError => onOutpostRenewalRequiredError(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutpostActiveCheckError,
        Action onMaximumAllowedOrdersCheckError,
        Action onValidZipCodeCheckError,
        Action onRackPhysicalPropertiesCheckError,
        Action onOperatingAddressExistenceCheckError,
        Action onShippingAddressExistenceCheckError,
        Action onCountryCodeMismatchCheckError,
        Action onOutpostGenerationMismatchError,
        Action onUnsupported,
        Action onOutpostIdMissingOnQuoteError,
        Action onEnterpriseSupportError,
        Action onShippingAddressMissingContactNameError,
        Action onShippingAddressMissingContactNumberError,
        Action onShippingAddressMissingContactInfoError,
        Action onOutpostStateChangedError,
        Action onOutpostNotFoundError,
        Action onOutpostRenewalRequiredError,
        Action<string> otherwise)
    {
        if (this == OutpostActiveCheckError) onOutpostActiveCheckError();
        else if (this == MaximumAllowedOrdersCheckError) onMaximumAllowedOrdersCheckError();
        else if (this == ValidZipCodeCheckError) onValidZipCodeCheckError();
        else if (this == RackPhysicalPropertiesCheckError) onRackPhysicalPropertiesCheckError();
        else if (this == OperatingAddressExistenceCheckError) onOperatingAddressExistenceCheckError();
        else if (this == ShippingAddressExistenceCheckError) onShippingAddressExistenceCheckError();
        else if (this == CountryCodeMismatchCheckError) onCountryCodeMismatchCheckError();
        else if (this == OutpostGenerationMismatchError) onOutpostGenerationMismatchError();
        else if (this == Unsupported) onUnsupported();
        else if (this == OutpostIdMissingOnQuoteError) onOutpostIdMissingOnQuoteError();
        else if (this == EnterpriseSupportError) onEnterpriseSupportError();
        else if (this == ShippingAddressMissingContactNameError) onShippingAddressMissingContactNameError();
        else if (this == ShippingAddressMissingContactNumberError) onShippingAddressMissingContactNumberError();
        else if (this == ShippingAddressMissingContactInfoError) onShippingAddressMissingContactInfoError();
        else if (this == OutpostStateChangedError) onOutpostStateChangedError();
        else if (this == OutpostNotFoundError) onOutpostNotFoundError();
        else if (this == OutpostRenewalRequiredError) onOutpostRenewalRequiredError();
        else otherwise(Value);
    }
}
