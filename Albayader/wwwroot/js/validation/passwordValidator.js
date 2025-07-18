let passwordValidations = {
    length: false,
    letter: false,
    capital: false,
    number: false,
    symbol: false
};

export function initPasswordValidation() {
    const $password = $('#password');
    const $pswdInfo = $('#pswd_info');
    const $passwordHolder = $('#passwordHolder');

    if (!$passwordHolder.length) return;

    $pswdInfo.css({ top: $passwordHolder.position().top });

    $(window).on('scroll', () => {
        $pswdInfo.css({ top: $passwordHolder.position().top + 80 });
    });

    $password
        .on('keyup', () => {
            const pswd = $password.val();

            updateRequirement(pswd.length >= 8, '#length', 'length');
            updateRequirement(/[A-z]/.test(pswd), '#letter', 'letter');
            updateRequirement(/[A-Z]/.test(pswd), '#capital', 'capital');
            updateRequirement(/\d/.test(pswd), '#number', 'number');
            updateRequirement(/[$-/:-?{-~!"^_@#`\[\]]/.test(pswd), '#Symbol', 'symbol');
        })
        .on('focus', () => {
            $pswdInfo.css({
                top: $passwordHolder.position().top + 80,
                right: 40
            }).show();
        })
        .on('blur', () => $pswdInfo.hide());
}

function updateRequirement(condition, selector, key) {
    if (condition) {
        $(selector).removeClass('invalid').addClass('valid');
        passwordValidations[key] = true;
    } else {
        $(selector).removeClass('valid').addClass('invalid');
        passwordValidations[key] = false;
    }
}

export function isPasswordValid() {
    return Object.values(passwordValidations).every(Boolean);
}
