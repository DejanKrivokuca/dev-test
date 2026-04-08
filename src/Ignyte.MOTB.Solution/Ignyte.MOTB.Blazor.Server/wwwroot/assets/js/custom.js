// JavaScript Document


// Fetch page dimensions for use in BannerTelerik.razor
window.registerResizeCallback = (dotNetHelper) => {
    window.addEventListener('resize', () => {
        dotNetHelper.invokeMethodAsync('OnResize', window.innerWidth, window.innerHeight);
    });
};

$(document).ready(function (e) {

    //   nav js
    const navbarMenu = document.getElementById("menu");
    const burgerMenu = document.getElementById("burger");
    const bgOverlay = document.getElementById("overlay");

    // Show Menu when Click the Burger
    // Hide Menu when Click the Overlay
    if (burgerMenu && navbarMenu && bgOverlay) {
        burgerMenu.addEventListener("click", () => {
            navbarMenu.classList.toggle("is-active");
            bgOverlay.classList.toggle("is-active");
        });

        bgOverlay.addEventListener("click", () => {
            navbarMenu.classList.toggle("is-active");
            bgOverlay.classList.toggle("is-active");
        });
    }

    // Hide Menu when Click the Links
    document.querySelectorAll(".menu-link").forEach((link) => {
        link.addEventListener("click", () => {
            navbarMenu.classList.remove("is-active");
            bgOverlay.classList.remove("is-active");
        });
    });

    // sticky header section
    $(window).on('scroll', function () {
        if ($(window).scrollTop()) {
            $('.header').addClass('sticky');
        }
        else {
            $('.header').removeClass('sticky');
        }
    });

    // custom select js
    $(".custom-select").each(function () {
        var classes = $(this).attr("class"),
            id = $(this).attr("id"),
            name = $(this).attr("name");
        var template = '<div class="' + classes + '">';
        template += '<span class="custom-select-trigger">' + $(this).attr("placeholder") + '</span>';
        template += '<div class="custom-options">';
        $(this).find("option").each(function () {
            template += '<span class="custom-option ' + $(this).attr("class") + '" data-value="' + $(this).attr("value") + '">' + $(this).html() + '</span>';
        });
        template += '</div></div>';

        $(this).wrap('<div class="custom-select-wrapper"></div>');
        $(this).hide();
        $(this).after(template);
    });
    $(".custom-option:first-of-type").hover(function () {
        $(this).parents(".custom-options").addClass("option-hover");
    }, function () {
        $(this).parents(".custom-options").removeClass("option-hover");
    });
    $(".custom-select-trigger").on("click", function () {
        $('html').one('click', function () {
            $(".custom-select").removeClass("opened");
        });
        $(this).parents(".custom-select").toggleClass("opened");
        event.stopPropagation();
    });
    $(".custom-option").on("click", function () {
        $(this).parents(".custom-select-wrapper").find("select").val($(this).data("value"));
        $(this).parents(".custom-options").find(".custom-option").removeClass("selection");
        $(this).addClass("selection");
        $(this).parents(".custom-select").removeClass("opened");
        $(this).parents(".custom-select").find(".custom-select-trigger").text($(this).text());
    });

    // show hide password js
    $(".toggle-password").click(function () {

        $(this).toggleClass("fa-eye-slash fa-eye");
        var input = $($(this).attr("toggle"));
        if (input.attr("type") == "password") {
            input.attr("type", "text");
        } else {
            input.attr("type", "password");
        }
    });

    // Tournament Challenge Modal Image Display Logic
    const tournamentChallengeModal = document.getElementById('tournamentChallengeModal');
    if (tournamentChallengeModal) {
        tournamentChallengeModal.addEventListener('show.bs.modal', (event) => {
            const button = event.relatedTarget;
            const idValue = button?.getAttribute('data-bs-id');
            const imagePrefix = 'tournamentChallengeImage';
            const imageIdToShow = `${imagePrefix}${idValue}`;
            const videoPrefix = 'tournamentChallengeVideo';
            const videoIdToShow = `${videoPrefix}${idValue}`;
            const modalBody = tournamentChallengeModal.querySelector('.modal-body');

            const imageElements = modalBody.querySelectorAll(`img[id^="${imagePrefix}"]`);
            imageElements.forEach((img) => {
                img.style.display = img.id === imageIdToShow ? 'block' : 'none';
            });

            const videoElements = modalBody.querySelectorAll(`video[id^="${videoPrefix}"]`);
            videoElements.forEach((video) => {
                video.style.display = video.id === videoIdToShow ? 'block' : 'none';
            });
        });
    }
});


$(".filter-button").click(function () {
    var value = $(this).attr('data-filter');

    if (value == "all") {
        //$('.filter').removeClass('hidden');
        $('.filter').show();
    }
    else {
        //            $('.filter[filter-item="'+value+'"]').removeClass('hidden');
        //            $(".filter").not('.filter[filter-item="'+value+'"]').addClass('hidden');
        $(".filter").not('.' + value).hide();
        $('.filter').filter('.' + value).show();

    }
});

if ($(".filter-button").removeClass("active")) {
    $(this).removeClass("active");
}
$(this).addClass("active");

$(".filter-button").click(function () {
    $('.acc').removeClass("active-filter-btn");
    $(this).addClass("active-filter-btn");
});



// Bracket 16 Mobile Jump to position

$("#btn-16-first-round").click(function () {
    console.log("first round clicked");
    $('#bracket-16-mobile-main').removeClass();
    $('#bracket-16-mobile-main').addClass("filter-section filter first-round tb-16-first-round");
});

$("#btn-16-second-round").click(function () {
    console.log("second round clicked");
    $('#bracket-16-mobile-main').removeClass();
    $('#bracket-16-mobile-main').addClass("filter-section filter first-round tb-16-second-round");
});

$("#btn-16-final-four").click(function () {
    console.log("final four clicked");
    $('#bracket-16-mobile-main').removeClass();
    $('#bracket-16-mobile-main').addClass("filter-section filter first-round tb-16-third-round");
});

$("#btn-16-championship").click(function () {
    console.log("championship clicked");
    $('#bracket-16-mobile-main').removeClass();
    $('#bracket-16-mobile-main').addClass("filter-section filter first-round tb-16-third-round tb-16-championship");
});


// Bracket 64 Left-Right Mobile Jump to position

$("#btn-64-lr-first-round").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-first-round");
});

$("#btn-64-lr-second-round").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-second-round");
});

$("#btn-64-lr-sweet-16").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-sweet-16");
});

$("#btn-64-lr-elite-8").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-elite-8");
});

$("#btn-64-lr-final-four").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-final-four");
});

$("#btn-64-lr-championship").click(function () {
    $('#bracket-64-lr-mobile-main').removeClass();
    $('#bracket-64-lr-mobile-main').addClass("filter-section filter first-round tb-64-lr-final-four tb-64-lr-championship");
});



// Wow animation

wow = new WOW(
    {

        offset: 100
    }
);
wow.init();


new WOW().init();



/****========= Mobile View ======================****/

//   nav js
$(document).on('click', '.menu-open-btn', function () {
    $(".dashboard-mobile-version-nav-link-section").addClass('dashboard-mobile-version-nav-link-section-add-class')
    $(this).hide()
    $('.menu-close-btn').show()
    $('.dashboard-mobile-version-section').addClass('dashboard-mobile-version-section-add-class')
});
$(document).on('click', '.menu-close-btn', function () {
    $(".dashboard-mobile-version-nav-link-section").removeClass('dashboard-mobile-version-nav-link-section-add-class')
    $(this).hide()
    $('.menu-open-btn').show()
    $('.dashboard-mobile-version-section').removeClass('dashboard-mobile-version-section-add-class')
});

// sticky header section
$(window).on('scroll', function () {
    if ($(window).scrollTop()) {
        $('.dashboard-mobile-version-nav').addClass('sticky');
        $('.mobile-menu').addClass('sticky');
    }
    else {
        $('.dashboard-mobile-version-nav').removeClass('sticky');
        $('.mobile-menu').removeClass('sticky');
    }
});

$('.mobile-filter-btn').click(function () {
    $('.dashboard-mobile-version-section').addClass('dashboard-mobile-version-section-add-class');
});
$('.filter-btn-close').click(function () {
    $('.dashboard-mobile-version-section').removeClass('dashboard-mobile-version-section-add-class');
});

// select team dropdown js start
$(document).on('click', '.faq-tab li a', function () {
    $(this).siblings('div.faq-content').stop().slideToggle();
    $(this).closest('li').siblings('li').find('div.faq-content').stop().slideUp();
    $(this).children('.plus-minus-icon').toggleClass("fa-plus fa-minus");
    $(this).closest('li').siblings('li').find('.plus-minus-icon').removeClass("fa-minus");
    $(this).closest('li').siblings('li').find('.plus-minus-icon').addClass("fa-plus");
});

// chatbox open close js

$('#chatbox-user-btn').click(function () {
    $('#group-dashboard-chatbox-message-section').show();
    $('#total-chatbox-user-section').hide();
});

$('#close-chatbox-message-section').click(function () {
    $('#total-chatbox-user-section').show();
    $('#group-dashboard-chatbox-message-section').hide();
});

// select team dropdown js end

// group-dashboard-home page Active Tournaments table first row hyper link js
$(".clickable-row").click(function () {
    window.location = $(this).data("href");
});
// group-dashboard-home page Active Tournaments table first row hyper link js end

// wheel roted js

function letsSpin() {

    var x = 1024; //min value
    var y = 9999; //max value

    var deg = Math.floor(Math.random() * (x - y)) + y;

    document.getElementById('wheel').style.transform = "rotate(" + deg + "deg)";

}

window.openInNewTab = function (url) {
    window.open(url, '_blank');
};

window.motbVideoDiagnostics = window.motbVideoDiagnostics || {};
window.motbVideoDiagnostics.register = function (videoId) {
    var video = document.getElementById(videoId);
    if (!video) {
        console.warn("[Video] Element not found", { id: videoId });
        return;
    }
    if (video.dataset.motbVideoDiagnostics === "1") {
        return;
    }

    video.dataset.motbVideoDiagnostics = "1";
    video.addEventListener("error", function () {
        var err = video.error;
        var code = err ? err.code : 0;
        var message = "";
        switch (code) {
            case 1:
                message = "MEDIA_ERR_ABORTED";
                break;
            case 2:
                message = "MEDIA_ERR_NETWORK";
                break;
            case 3:
                message = "MEDIA_ERR_DECODE";
                break;
            case 4:
                message = "MEDIA_ERR_SRC_NOT_SUPPORTED";
                break;
            default:
                message = "MEDIA_ERR_UNKNOWN";
                break;
        }
        console.error("[Video] Load error", {
            id: videoId,
            code: code,
            message: message,
            src: video.currentSrc || video.src
        });
    });
};

// Hide a Bootstrap modal by its element ID (called from Blazor via JSInterop)
window.hideBootstrapModal = function (id) {
    bootstrap.Modal.getInstance(document.getElementById(id))?.hide();
};
