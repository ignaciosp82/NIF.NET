using NIF.NET;

INIFValidator validator = new NIFValidator();
return validator.IsValid("12345678Z")
    && validator.IsValid("X1234567L", NIFType.Foreigner)
    && validator.IsValid("A87692000", NIFType.LegalPerson)
    && !validator.IsValid("ABC12345678Z") ? 0 : 1;
