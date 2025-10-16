/**
 * AdminLTE Demo Menu
 * ------------------
 * You should not use this file in production.
 * This file is for demo purposes only.
 */

/* eslint-disable camelcase */

(function ($) {
  'use strict'

  function capitalizeFirstLetter(string) {
    return string.charAt(0).toUpperCase() + string.slice(1)
  }

  function createSkinBlock(colors, callback, noneSelected) {
    var $block = $('<select />', {
      class: noneSelected ? 'custom-select mb-3 border-0' : 'custom-select mb-3 text-light border-0 ' + colors[0].replace(/accent-|navbar-/, 'bg-')
    })

    if (noneSelected) {
      var $default = $('<option />', {
        text: 'None Selected'
      })
      if (callback) {
        $default.on('click', callback)
      }

      $block.append($default)
    }

    colors.forEach(function (color) {
      var $color = $('<option />', {
        class: (typeof color === 'object' ? color.join(' ') : color).replace('navbar-', 'bg-').replace('accent-', 'bg-'),
        text: capitalizeFirstLetter((typeof color === 'object' ? color.join(' ') : color).replace(/navbar-|accent-|bg-/, '').replace('-', ' '))
      })

      $block.append($color)

      $color.data('color', color)

      if (callback) {
        $color.on('click', callback)
      }
    })

    return $block
  }

  var $sidebar = $('.control-sidebar')
  var $container = $('<div />', {
    class: 'p-3 control-sidebar-content'
  })

  $sidebar.append($container)

  // Checkboxes

  $container.append(
    '<h5>Customize AdminLTE</h5><hr class="mb-2"/>'
  )

  var $dark_mode_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('dark-mode'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('dark-mode')
    } else {
      $('body').removeClass('dark-mode')
    }
  })
  var $dark_mode_container = $('<div />', { class: 'mb-4' }).append($dark_mode_checkbox).append('<span>Dark Mode</span>')
  $container.append($dark_mode_container)

  $container.append('<h6>Header Options</h6>')
  var $header_fixed_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('layout-navbar-fixed'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('layout-navbar-fixed')
    } else {
      $('body').removeClass('layout-navbar-fixed')
    }
  })
  var $header_fixed_container = $('<div />', { class: 'mb-1' }).append($header_fixed_checkbox).append('<span>Fixed</span>')
  $container.append($header_fixed_container)

  var $dropdown_legacy_offset_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.main-header').hasClass('dropdown-legacy'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.main-header').addClass('dropdown-legacy')
    } else {
      $('.main-header').removeClass('dropdown-legacy')
    }
  })
  var $dropdown_legacy_offset_container = $('<div />', { class: 'mb-1' }).append($dropdown_legacy_offset_checkbox).append('<span>Dropdown Legacy Offset</span>')
  $container.append($dropdown_legacy_offset_container)

  var $no_border_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.main-header').hasClass('border-bottom-0'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.main-header').addClass('border-bottom-0')
    } else {
      $('.main-header').removeClass('border-bottom-0')
    }
  })
  var $no_border_container = $('<div />', { class: 'mb-4' }).append($no_border_checkbox).append('<span>No border</span>')
  $container.append($no_border_container)

  $container.append('<h6>Sidebar Options</h6>')

  var $sidebar_collapsed_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('sidebar-collapse'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('sidebar-collapse')
      $(window).trigger('resize')
    } else {
      $('body').removeClass('sidebar-collapse')
      $(window).trigger('resize')
    }
  })
  var $sidebar_collapsed_container = $('<div />', { class: 'mb-1' }).append($sidebar_collapsed_checkbox).append('<span>Collapsed</span>')
  $container.append($sidebar_collapsed_container)

  $(document).on('collapsed.lte.pushmenu', '[data-widget="pushmenu"]', function () {
    $sidebar_collapsed_checkbox.prop('checked', true)
  })
  $(document).on('shown.lte.pushmenu', '[data-widget="pushmenu"]', function () {
    $sidebar_collapsed_checkbox.prop('checked', false)
  })

  var $sidebar_fixed_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('layout-fixed'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('layout-fixed')
      $(window).trigger('resize')
    } else {
      $('body').removeClass('layout-fixed')
      $(window).trigger('resize')
    }
  })
  var $sidebar_fixed_container = $('<div />', { class: 'mb-1' }).append($sidebar_fixed_checkbox).append('<span>Fixed</span>')
  $container.append($sidebar_fixed_container)

  var $sidebar_mini_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('sidebar-mini'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('sidebar-mini')
    } else {
      $('body').removeClass('sidebar-mini')
    }
  })
  var $sidebar_mini_container = $('<div />', { class: 'mb-1' }).append($sidebar_mini_checkbox).append('<span>Sidebar Mini</span>')
  $container.append($sidebar_mini_container)

  var $sidebar_mini_md_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('sidebar-mini-md'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('sidebar-mini-md')
    } else {
      $('body').removeClass('sidebar-mini-md')
    }
  })
  var $sidebar_mini_md_container = $('<div />', { class: 'mb-1' }).append($sidebar_mini_md_checkbox).append('<span>Sidebar Mini MD</span>')
  $container.append($sidebar_mini_md_container)

  var $sidebar_mini_xs_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('sidebar-mini-xs'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('sidebar-mini-xs')
    } else {
      $('body').removeClass('sidebar-mini-xs')
    }
  })
  var $sidebar_mini_xs_container = $('<div />', { class: 'mb-1' }).append($sidebar_mini_xs_checkbox).append('<span>Sidebar Mini XS</span>')
  $container.append($sidebar_mini_xs_container)

  var $flat_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('nav-flat'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('nav-flat')
    } else {
      $('.nav-sidebar').removeClass('nav-flat')
    }
  })
  var $flat_sidebar_container = $('<div />', { class: 'mb-1' }).append($flat_sidebar_checkbox).append('<span>Nav Flat Style</span>')
  $container.append($flat_sidebar_container)

  var $legacy_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('nav-legacy'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('nav-legacy')
    } else {
      $('.nav-sidebar').removeClass('nav-legacy')
    }
  })
  var $legacy_sidebar_container = $('<div />', { class: 'mb-1' }).append($legacy_sidebar_checkbox).append('<span>Nav Legacy Style</span>')
  $container.append($legacy_sidebar_container)

  var $compact_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('nav-compact'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('nav-compact')
    } else {
      $('.nav-sidebar').removeClass('nav-compact')
    }
  })
  var $compact_sidebar_container = $('<div />', { class: 'mb-1' }).append($compact_sidebar_checkbox).append('<span>Nav Compact</span>')
  $container.append($compact_sidebar_container)

  var $child_indent_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('nav-child-indent'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('nav-child-indent')
    } else {
      $('.nav-sidebar').removeClass('nav-child-indent')
    }
  })
  var $child_indent_sidebar_container = $('<div />', { class: 'mb-1' }).append($child_indent_sidebar_checkbox).append('<span>Nav Child Indent</span>')
  $container.append($child_indent_sidebar_container)

  var $child_hide_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('nav-collapse-hide-child'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('nav-collapse-hide-child')
    } else {
      $('.nav-sidebar').removeClass('nav-collapse-hide-child')
    }
  })
  var $child_hide_sidebar_container = $('<div />', { class: 'mb-1' }).append($child_hide_sidebar_checkbox).append('<span>Nav Child Hide on Collapse</span>')
  $container.append($child_hide_sidebar_container)

  var $no_expand_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.main-sidebar').hasClass('sidebar-no-expand'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.main-sidebar').addClass('sidebar-no-expand')
    } else {
      $('.main-sidebar').removeClass('sidebar-no-expand')
    }
  })
  var $no_expand_sidebar_container = $('<div />', { class: 'mb-4' }).append($no_expand_sidebar_checkbox).append('<span>Disable Hover/Focus Auto-Expand</span>')
  $container.append($no_expand_sidebar_container)

  $container.append('<h6>Footer Options</h6>')
  var $footer_fixed_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('layout-footer-fixed'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('layout-footer-fixed')
    } else {
      $('body').removeClass('layout-footer-fixed')
    }
  })
  var $footer_fixed_container = $('<div />', { class: 'mb-4' }).append($footer_fixed_checkbox).append('<span>Fixed</span>')
  $container.append($footer_fixed_container)

  $container.append('<h6>Small Text Options</h6>')

  var $text_sm_body_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('body').hasClass('text-sm'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('body').addClass('text-sm')
    } else {
      $('body').removeClass('text-sm')
    }
  })
  var $text_sm_body_container = $('<div />', { class: 'mb-1' }).append($text_sm_body_checkbox).append('<span>Body</span>')
  $container.append($text_sm_body_container)

  var $text_sm_header_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.main-header').hasClass('text-sm'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.main-header').addClass('text-sm')
    } else {
      $('.main-header').removeClass('text-sm')
    }
  })
  var $text_sm_header_container = $('<div />', { class: 'mb-1' }).append($text_sm_header_checkbox).append('<span>Navbar</span>')
  $container.append($text_sm_header_container)

  var $text_sm_brand_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.brand-link').hasClass('text-sm'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.brand-link').addClass('text-sm')
    } else {
      $('.brand-link').removeClass('text-sm')
    }
  })
  var $text_sm_brand_container = $('<div />', { class: 'mb-1' }).append($text_sm_brand_checkbox).append('<span>Brand</span>')
  $container.append($text_sm_brand_container)

  var $text_sm_sidebar_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.nav-sidebar').hasClass('text-sm'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.nav-sidebar').addClass('text-sm')
    } else {
      $('.nav-sidebar').removeClass('text-sm')
    }
  })
  var $text_sm_sidebar_container = $('<div />', { class: 'mb-1' }).append($text_sm_sidebar_checkbox).append('<span>Sidebar Nav</span>')
  $container.append($text_sm_sidebar_container)

  var $text_sm_footer_checkbox = $('<input />', {
    type: 'checkbox',
    value: 1,
    checked: $('.main-footer').hasClass('text-sm'),
    class: 'mr-1'
  }).on('click', function () {
    if ($(this).is(':checked')) {
      $('.main-footer').addClass('text-sm')
    } else {
      $('.main-footer').removeClass('text-sm')
    }
  })
  var $text_sm_footer_container = $('<div />', { class: 'mb-4' }).append($text_sm_footer_checkbox).append('<span>Footer</span>')
  $container.append($text_sm_footer_container)

  // Color Arrays

  var navbar_dark_skins = [
    'navbar-primary',
    'navbar-secondary',
    'navbar-info',
    'navbar-success',
    'navbar-danger',
    'navbar-indigo',
    'navbar-purple',
    'navbar-pink',
    'navbar-navy',
    'navbar-lightblue',
    'navbar-teal',
    'navbar-cyan',
    'navbar-dark',
    'navbar-gray-dark',
    'navbar-gray'
  ]

  var navbar_light_skins = [
    'navbar-light',
    'navbar-warning',
    'navbar-white',
    'navbar-orange'
  ]

  var sidebar_colors = [
    'bg-primary',
    'bg-warning',
    'bg-info',
    'bg-danger',
    'bg-success',
    'bg-indigo',
    'bg-lightblue',
    'bg-navy',
    'bg-purple',
    'bg-fuchsia',
    'bg-pink',
    'bg-maroon',
    'bg-orange',
    'bg-lime',
    'bg-teal',
    'bg-olive'
  ]

  var accent_colors = [
    'accent-primary',
    'accent-warning',
    'accent-info',
    'accent-danger',
    'accent-success',
    'accent-indigo',
    'accent-lightblue',
    'accent-navy',
    'accent-purple',
    'accent-fuchsia',
    'accent-pink',
    'accent-maroon',
    'accent-orange',
    'accent-lime',
    'accent-teal',
    'accent-olive'
  ]

  var sidebar_skins = [
    'sidebar-dark-primary',
    'sidebar-dark-warning',
    'sidebar-dark-info',
    'sidebar-dark-danger',
    'sidebar-dark-success',
    'sidebar-dark-indigo',
    'sidebar-dark-lightblue',
    'sidebar-dark-navy',
    'sidebar-dark-purple',
    'sidebar-dark-fuchsia',
    'sidebar-dark-pink',
    'sidebar-dark-maroon',
    'sidebar-dark-orange',
    'sidebar-dark-lime',
    'sidebar-dark-teal',
    'sidebar-dark-olive',
    'sidebar-light-primary',
    'sidebar-light-warning',
    'sidebar-light-info',
    'sidebar-light-danger',
    'sidebar-light-success',
    'sidebar-light-indigo',
    'sidebar-light-lightblue',
    'sidebar-light-navy',
    'sidebar-light-purple',
    'sidebar-light-fuchsia',
    'sidebar-light-pink',
    'sidebar-light-maroon',
    'sidebar-light-orange',
    'sidebar-light-lime',
    'sidebar-light-teal',
    'sidebar-light-olive'
  ]

  // Navbar Variants

  $container.append('<h6>Navbar Variants</h6>')

  var $navbar_variants = $('<div />', {
    class: 'd-flex'
  })
  var navbar_all_colors = navbar_dark_skins.concat(navbar_light_skins)
  var $navbar_variants_colors = createSkinBlock(navbar_all_colors, function () {
    var color = $(this).data('color')
    var $main_header = $('.main-header')
    $main_header.removeClass('navbar-dark').removeClass('navbar-light')
    navbar_all_colors.forEach(function (color) {
      $main_header.removeClass(color)
    })

    $(this).parent().removeClass().addClass('custom-select mb-3 text-light border-0 ')

    if (navbar_dark_skins.indexOf(color) > -1) {
      $main_header.addClass('navbar-dark')
      $(this).parent().addClass(color).addClass('text-light')
    } else {
      $main_header.addClass('navbar-light')
      $(this).parent().addClass(color)
    }

    $main_header.addClass(color)
  })

  var active_navbar_color = null
  $('.main-header')[0].classList.forEach(function (className) {
    if (navbar_all_colors.indexOf(className) > -1 && active_navbar_color === null) {
      active_navbar_color = className.replace('navbar-', 'bg-')
    }
  })

  $navbar_variants_colors.find('option.' + active_navbar_color).prop('selected', true)
  $navbar_variants_colors.removeClass().addClass('custom-select mb-3 text-light border-0 ').addClass(active_navbar_color)

  $navbar_variants.append($navbar_variants_colors)

  $container.append($navbar_variants)

  // Sidebar Colors

  $container.append('<h6>Accent Color Variants</h6>')
  var $accent_variants = $('<div />', {
    class: 'd-flex'
  })
  $container.append($accent_variants)
  $container.append(createSkinBlock(accent_colors, function () {
    var color = $(this).data('color')
    var accent_class = color
    var $body = $('body')
    accent_colors.forEach(function (skin) {
      $body.removeClass(skin)
    })

    $body.addClass(accent_class)
  }, true))

  var active_accent_color = null
  $('body')[0].classList.forEach(function (className) {
    if (accent_colors.indexOf(className) > -1 && active_accent_color === null) {
      active_accent_color = className.replace('navbar-', 'bg-')
    }
  })

  // $accent_variants.find('option.' + active_accent_color).prop('selected', true)
  // $accent_variants.removeClass().addClass('custom-select mb-3 text-light border-0 ').addClass(active_accent_color)

  $container.append('<h6>Dark Sidebar Variants</h6>')
  var $sidebar_variants_dark = $('<div />', {
    class: 'd-flex'
  })
  $container.append($sidebar_variants_dark)
  var $sidebar_dark_variants = createSkinBlock(sidebar_colors, function () {
    var color = $(this).data('color')
    var sidebar_class = 'sidebar-dark-' + color.replace('bg-', '')
    var $sidebar = $('.main-sidebar')
    sidebar_skins.forEach(function (skin) {
      $sidebar.removeClass(skin)
      $sidebar_light_variants.removeClass(skin.replace('sidebar-dark-', 'bg-')).removeClass('text-light')
    })

    $(this).parent().removeClass().addClass('custom-select mb-3 text-light border-0').addClass(color)

    $sidebar_light_variants.find('option').prop('selected', false)
    $sidebar.addClass(sidebar_class)
    $('.sidebar').removeClass('os-theme-dark').addClass('os-theme-light')
  }, true)
  $container.append($sidebar_dark_variants)

  var active_sidebar_dark_color = null
  $('.main-sidebar')[0].classList.forEach(function (className) {
    var color = className.replace('sidebar-dark-', 'bg-')
    if (sidebar_colors.indexOf(color) > -1 && active_sidebar_dark_color === null) {
      active_sidebar_dark_color = color
    }
  })

  $sidebar_dark_variants.find('option.' + active_sidebar_dark_color).prop('selected', true)
  $sidebar_dark_variants.removeClass().addClass('custom-select mb-3 text-light border-0 ').addClass(active_sidebar_dark_color)

  $container.append('<h6>Light Sidebar Variants</h6>')
  var $sidebar_variants_light = $('<div />', {
    class: 'd-flex'
  })
  $container.append($sidebar_variants_light)
  var $sidebar_light_variants = createSkinBlock(sidebar_colors, function () {
    var color = $(this).data('color')
    var sidebar_class = 'sidebar-light-' + color.replace('bg-', '')
    var $sidebar = $('.main-sidebar')
    sidebar_skins.forEach(function (skin) {
      $sidebar.removeClass(skin)
      $sidebar_dark_variants.removeClass(skin.replace('sidebar-light-', 'bg-')).removeClass('text-light')
    })

    $(this).parent().removeClass().addClass('custom-select mb-3 text-light border-0').addClass(color)

    $sidebar_dark_variants.find('option').prop('selected', false)
    $sidebar.addClass(sidebar_class)
    $('.sidebar').removeClass('os-theme-light').addClass('os-theme-dark')
  }, true)
  $container.append($sidebar_light_variants)

  var active_sidebar_light_color = null
  $('.main-sidebar')[0].classList.forEach(function (className) {
    var color = className.replace('sidebar-light-', 'bg-')
    if (sidebar_colors.indexOf(color) > -1 && active_sidebar_light_color === null) {
      active_sidebar_light_color = color
    }
  })

  if (active_sidebar_light_color !== null) {
    $sidebar_light_variants.find('option.' + active_sidebar_light_color).prop('selected', true)
    $sidebar_light_variants.removeClass().addClass('custom-select mb-3 text-light border-0 ').addClass(active_sidebar_light_color)
  }

  var logo_skins = navbar_all_colors
  $container.append('<h6>Brand Logo Variants</h6>')
  var $logo_variants = $('<div />', {
    class: 'd-flex'
  })
  $container.append($logo_variants)
  var $clear_btn = $('<a />', {
    href: '#'
  }).text('clear').on('click', function (e) {
    e.preventDefault()
    var $logo = $('.brand-link')
    logo_skins.forEach(function (skin) {
      $logo.removeClass(skin)
    })
  })

  var $brand_variants = createSkinBlock(logo_skins, function () {
    var color = $(this).data('color')
    var $logo = $('.brand-link')

    if (color === 'navbar-light' || color === 'navbar-white') {
      $logo.addClass('text-black')
    } else {
      $logo.removeClass('text-black')
    }

    logo_skins.forEach(function (skin) {
      $logo.removeClass(skin)
    })

    if (color) {
      $(this).parent().removeClass().addClass('custom-select mb-3 border-0').addClass(color).addClass(color !== 'navbar-light' && color !== 'navbar-white' ? 'text-light' : '')
    } else {
      $(this).parent().removeClass().addClass('custom-select mb-3 border-0')
    }

    $logo.addClass(color)
  }, true).append($clear_btn)
  $container.append($brand_variants)

  var active_brand_color = null
  $('.brand-link')[0].classList.forEach(function (className) {
    if (logo_skins.indexOf(className) > -1 && active_brand_color === null) {
      active_brand_color = className.replace('navbar-', 'bg-')
    }
  })

  if (active_brand_color) {
    $brand_variants.find('option.' + active_brand_color).prop('selected', true)
    $brand_variants.removeClass().addClass('custom-select mb-3 text-light border-0 ').addClass(active_brand_color)
  }
})(jQuery)



        // JavaScript Document
        function HariciLinkler() {
            "use strict";
            if (!document.getElementsByTagName) { return; }
            var linkler = document.getElementsByTagName("a");
            var linklerAdet = linkler.length;
            for (var i = 0; i < linklerAdet; i++) {
                var tekLink = linkler[i];
                if (tekLink.getAttribute("href") && (tekLink.getAttribute("rel") === "external" || tekLink.getAttribute("rel") === "external nofollow")) {
                    tekLink.target = "_blank";
                }
            }
        }

$(function () {
    $('#form1').validate({
        rules: {
            ctl00$ContentPlaceHolder1$trtxtMenuAdi: "required",

            ctl00$ContentPlaceHolder1$trtxtKategoriAdi: "required",
            ctl00$ContentPlaceHolder1$trtxtRenkAdi: "required",
            ctl00$ContentPlaceHolder1$trtxtBedenAdi: "required",
            ctl00$ContentPlaceHolder1$trtxtMarkaAdi: "required",
            ctl00$ContentPlaceHolder1$trtxtUrunAdi: "required",
            ctl00$ContentPlaceHolder1$txtBaslik: "required",
            ctl00$ContentPlaceHolder1$trtxtBaslik: "required",
            ctl00$ContentPlaceHolder1$trtxtVideo: "required",
            ctl00$ContentPlaceHolder1$txtKatAdi: "required",
            ctl00$ContentPlaceHolder1$txtKadi: "required",
            ctl00$ContentPlaceHolder1$txtAd: "required",
            ctl00$ContentPlaceHolder1$txtSoyad: "required",
            ctl00$ContentPlaceHolder1$txtPassword: "required",
            ctl00$ContentPlaceHolder1$txtName: "required",
            //ctl00$ContentPlaceHolder1$txtSurname: "required",
            ctl00$ContentPlaceHolder1$txtUsername: "required",

            ctl00$ContentPlaceHolder1$txtSifre: "required",
            ctl00$ContentPlaceHolder1$txtFirma: "required",
            ctl00$ContentPlaceHolder1$txtVideoUrl: "required",
            ctl00$ContentPlaceHolder1$txtAdSoyad: "required",
            ctl00$ContentPlaceHolder1$txtFiyat: "required",
            ctl00$ContentPlaceHolder1$txtAlan: "required",
            ctl00$ContentPlaceHolder1$txtProjeNo: "required",

            ctl00$ContentPlaceHolder1$txtEmail: {
                required: true,
                email: true
            }
        },
        messages: {
            ctl00$ContentPlaceHolder1$trtxtMenuAdi: "",

            ctl00$ContentPlaceHolder1$trtxtKategoriAdi: "",
            ctl00$ContentPlaceHolder1$trtxtRenkAdi: "",
            ctl00$ContentPlaceHolder1$trtxtBedenAdi: "",
            ctl00$ContentPlaceHolder1$trtxtMarkaAdi: "",
            ctl00$ContentPlaceHolder1$trtxtUrunAdi: "",
            ctl00$ContentPlaceHolder1$txtBaslik: "",
            ctl00$ContentPlaceHolder1$trtxtBaslik: "",
            ctl00$ContentPlaceHolder1$trtxtVideo: "",
            ctl00$ContentPlaceHolder1$txtKatAdi: "",
            ctl00$ContentPlaceHolder1$txtKadi: "",
            ctl00$ContentPlaceHolder1$txtAd: "",
            ctl00$ContentPlaceHolder1$txtSoyad: "",
            ctl00$ContentPlaceHolder1$txtName: "",
            //ctl00$ContentPlaceHolder1$txtSurname: "",
            ctl00$ContentPlaceHolder1$txtUsername: "",
            ctl00$ContentPlaceHolder1$txtPassword: "",
            ctl00$ContentPlaceHolder1$txtEmail: "",
            ctl00$ContentPlaceHolder1$txtSifre: "",
            ctl00$ContentPlaceHolder1$txtFirma: "",
            ctl00$ContentPlaceHolder1$txtVideoUrl: "",
            ctl00$ContentPlaceHolder1$txtAdSoyad: "",
            ctl00$ContentPlaceHolder1$txtFiyat: "",
            ctl00$ContentPlaceHolder1$txtAlan: "",
            ctl00$ContentPlaceHolder1$txtProjeNo: "",
        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: function (element, errorClass, validClass) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element, errorClass, validClass) {
            $(element).removeClass('is-invalid');
        }
    });
});

function SayiKontrol(e) {
    olay = document.all ? window.event : e;
    tus = document.all ? olay.keyCode : olay.which;
    if (tus < 48 || tus > 57) {
        if (document.all) { olay.returnValue = false; } else { olay.preventDefault(); }
    }
}


function CurrencyFormat(obj) {

    var elementValue = obj.value;
    var afterSeperator;
    var beforeSeperator;
    var newBefore = '';
    elementValue = elementValue.replace('.', '');
    if (elementValue.toString().indexOf(',') > -1) {
        afterSeperator = elementValue.split(',')[1];
        beforeSeperator = elementValue.split(',')[0];
    }
    else {
        beforeSeperator = elementValue;
        afterSeperator = '';
    }


    var count = 0;
    for (var i = 0; i < beforeSeperator.length; i++) {
        count++;
        newBefore = beforeSeperator.substring(beforeSeperator.length - i - 1, beforeSeperator.length - i) + newBefore;
        if (count == 3) {
            if (i != beforeSeperator.length - 1) {
                newBefore = '.' + newBefore;
                count = 0;
            }
        }
    }
    obj.value = newBefore + '.' + afterSeperator;
    obj.value = obj.value.substring(0, obj.value.length - 1);
}


//* jQuery.counter.js (jQuery Character and Word Counter plugin)
//* v2.1 (c) Wilkins Fernandez
//* MIT License
; (function (a) { a.fn.extend({ counter: function (b) { var c = { type: "char", count: "down", goal: 140, text: true, msg: "" }, d = "", e = "", f = false, b = a.extend({}, c, b), g = { init: function (b) { var c = b.attr("id"), e = c + "_count"; g.isLimitless(); a("<div/>").attr("id", c + "_counter").html('<span id=' + e + ' class="lbl info_bg"/> ' + g.setMsg()).insertAfter(b); d = a("#" + e); g.bind(b) }, bind: function (a) { a.bind("keypress.counter keydown.counter keyup.counter blur.counter focus.counter change.counter paste.counter", g.updateCounter); a.bind("keydown.counter", g.doStopTyping); a.trigger("keydown") }, isLimitless: function () { if (b.goal === "sky") { b.count = "up"; f = true; return f } }, setMsg: function () { if (b.msg !== "") { return b.msg } if (b.text === false) { return "" } if (f) { if (b.msg !== "") { return b.msg } else { return "" } } this.text = "character word left max".split(" "); this.chars = "s ( )".split(" "); this.msg = null; switch (b.type) { case "char": if (b.count === c.count && b.text) { this.msg = this.text[0] + this.chars[1] + this.chars[0] + this.chars[2] + " " + this.text[2] } else if (b.count === "up" && b.text) { this.msg = this.text[0] + this.chars[0] + " " + this.chars[1] + b.goal + " " + this.text[3] + this.chars[2] } break; case "word": if (b.count === c.count && b.text) { this.msg = this.text[1] + this.chars[1] + this.chars[0] + this.chars[2] + " " + this.text[2] } else if (b.count === "up" && b.text) { this.msg = this.text[1] + this.chars[1] + this.chars[0] + this.chars[2] + " " + this.chars[1] + b.goal + " " + this.text[3] + this.chars[2] } break; default: }return this.msg }, getWords: function (b) { if (b !== "") { return a.trim(b).replace(/\s+/g, " ").split(" ").length } else { return 0 } }, updateCounter: function (f) { var h = a(this); if (e < 0 || e > b.goal) { g.passedGoal(h) } if (b.type === c.type) { if (b.count === c.count) { e = b.goal - h.val().length; if (e <= 0) { d.text("0") } else { d.text(e) } } else if (b.count === "up") { e = h.val().length; d.text(e) } } else if (b.type === "word") { if (b.count === c.count) { e = g.getWords(h.val()); if (e <= b.goal) { e = b.goal - e; d.text(e) } else { d.text("0") } } else if (b.count === "up") { e = g.getWords(h.val()); d.text(e) } } return }, doStopTyping: function (a) { var d = [46, 8, 9, 35, 36, 37, 38, 39, 40, 32]; if (g.isGoalReached(a)) { if (a.keyCode !== d[0] && a.keyCode !== d[1] && a.keyCode !== d[2] && a.keyCode !== d[3] && a.keyCode !== d[4] && a.keyCode !== d[5] && a.keyCode !== d[6] && a.keyCode !== d[7] && a.keyCode !== d[8]) { if (b.type === c.type) { return false } else if (a.keyCode !== d[9] && a.keyCode !== d[1] && b.type != c.type) { return true } else { return false } } } }, isGoalReached: function (a, d) { if (f) { return false } if (b.count === c.count) { d = 0; return e <= d ? true : false } else { d = b.goal; return e >= d ? true : false } }, wordStrip: function (b, c) { var d = c.replace(/\s+/g, " ").split(" ").length; c = a.trim(c); if (b <= 0 || b === d) { return c } else { c = a.trim(c).split(" "); c.splice(b, d, ""); return a.trim(c.join(" ")) } }, passedGoal: function (a) { var c = a.val(); if (b.type === "word") { a.val(g.wordStrip(b.goal, c)) } if (b.type === "char") { a.val(c.substring(0, b.goal)) } if (b.type === "down") { d.val("0") } if (b.type === "up") { d.val(b.goal) } } }; return this.each(function () { g.init(a(this)) }) } }) })(jQuery)

    //* http://mths.be/placeholder v1.8.7 by @mathias
    ; (function (f, h, c) { var a = 'placeholder' in h.createElement('input'), d = 'placeholder' in h.createElement('textarea'), i = c.fn, j; if (a && d) { j = i.placeholder = function () { return this }; j.input = j.textarea = true } else { j = i.placeholder = function () { return this.filter((a ? 'textarea' : ':input') + '[placeholder]').not('.placeholder').bind('focus.placeholder', b).bind('blur.placeholder', e).trigger('blur.placeholder').end() }; j.input = a; j.textarea = d; c(function () { c(h).delegate('form', 'submit.placeholder', function () { var k = c('.placeholder', this).each(b); setTimeout(function () { k.each(e) }, 10) }) }); c(f).bind('unload.placeholder', function () { c('.placeholder').val('') }) } function g(l) { var k = {}, m = /^jQuery\d+$/; c.each(l.attributes, function (o, n) { if (n.specified && !m.test(n.name)) { k[n.name] = n.value } }); return k } function b() { var k = c(this); if (k.val() === k.attr('placeholder') && k.hasClass('placeholder')) { if (k.data('placeholder-password')) { k.hide().next().show().focus().attr('id', k.removeAttr('id').data('placeholder-id')) } else { k.val('').removeClass('placeholder') } } } function e() { var o, n = c(this), k = n, m = this.id; if (n.val() === '') { if (n.is(':password')) { if (!n.data('placeholder-textinput')) { try { o = n.clone().attr({ type: 'text' }) } catch (l) { o = c('<input>').attr(c.extend(g(this), { type: 'text' })) } o.removeAttr('name').data('placeholder-password', true).data('placeholder-id', m).bind('focus.placeholder', b); n.data('placeholder-textinput', o).data('placeholder-id', m).before(o) } n = n.removeAttr('id').hide().prev().attr('id', m).show() } n.addClass('placeholder').val(n.attr('placeholder')) } else { n.removeClass('placeholder') } } }(this, document, jQuery));



//* textarea limiter
prth_limiter = {
    init: function () {
        $("#ContentPlaceHolder1_txtTitletr").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_txtTitleen").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_trtxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_entxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_frtxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_detxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_estxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_pttxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_rutxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_artxtTitle").counter({
            goal: 70,
            msg: "Maksimum 70 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_txtDesctr").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_txtDescen").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_trtxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_entxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_frtxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_detxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_estxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_pttxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_rutxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_artxtDesc").counter({
            goal: 160,
            msg: "Maksimum 160 karakter olmalıdır."
        });
        $("#ContentPlaceHolder1_txtKeywtr").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_txtKeywen").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_trtxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_entxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_frtxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_detxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_estxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_pttxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_rutxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#ContentPlaceHolder1_artxtKeyw").counter({
            goal: 260,
            msg: "Maksimum 260 karakter olmalıdır.Her bir kelimeden sonra virgül koyup, boşluk bırakılmalıdır."
        });
        $("#txtarea_limit_words").counter({
            goal: 20,
            type: 'word'
        });
        function getir() {
            $(function () {
                $("#ContentPlaceHolder1_trtxtTitle_count").val(70 - $("#ContentPlaceHolder1_trtxtTitle").val().length);
                $("#ContentPlaceHolder1_entxtTitle_count").val(70 - $("#ContentPlaceHolder1_entxtTitle").val().length);
                $("#ContentPlaceHolder1_trtxtDesc_count").val(160 - $("#ContentPlaceHolder1_trtxtDesc").val().length);
                $("#ContentPlaceHolder1_entxtDesc_count").val(160 - $("#ContentPlaceHolder1_entxtDesc").val().length);
                $("#ContentPlaceHolder1_trtxtKeyw_count").val(260 - $("#ContentPlaceHolder1_trtxtKeyw").val().length);
                $("#ContentPlaceHolder1_entxtKeyw_count").val(260 - $("#ContentPlaceHolder1_entxtKeyw").val().length);

                $("#ContentPlaceHolder1_txtTitletr_count").val(70 - $("#ContentPlaceHolder1_txtTitletr").val().length);
                $("#ContentPlaceHolder1_txtTitleen_count").val(70 - $("#ContentPlaceHolder1_txtTitleen").val().length);
                $("#ContentPlaceHolder1_txtDesctr_count").val(160 - $("#ContentPlaceHolder1_txtDesctr").val().length);
                $("#ContentPlaceHolder1_txtDescen_count").val(160 - $("#ContentPlaceHolder1_txtDescen").val().length);
                $("#ContentPlaceHolder1_txtKeywtr_count").val(260 - $("#ContentPlaceHolder1_txtKeywtr").val().length);
                $("#ContentPlaceHolder1_txtKeywen_count").val(260 - $("#ContentPlaceHolder1_txtKeywen").val().length);
            });
        }
    }
};