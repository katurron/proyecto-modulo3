* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: Arial, Helvetica, sans-serif;
  color: #12391f;
  background-color: #f4fff8;
}

.hero__image-container {
  display: flex;
  justify-content: center;
}

.hero__image {
  width: 360px;
  min-height: 260px;
  object-fit: contain;
}

/* img */
img {
  max-width: 100%;
  display: block;
}

/*  */
.fondo {
  background-color: #b9f7cd;
}

.fondoclaro {
  background-color: #f4fff8;
}

.hero__button,
.services__button,
.description__button {
  background-color: #1f5c2e;
  border: none;
  border-radius: 22px;
  padding: 10px 24px;
  font-size: 14px;
  font-weight: 600;
}

.hero__button:hover,
.services__button:hover,
.description__button:hover {
  background-color: #143f20;
}

.service-cards {
  display: flex;
  flex-direction: column;
  gap: 80px;
  padding: 80px 8%;
  max-width: 1100px;
  margin: 0 auto;
}

.service-cards__item {
  width: 100%;
  max-width: 700px !important;
  background-color: #c8f8d9;
  border: none;
  border-radius: 18px;
  margin: 0 !important;
}

.service-cards__item:nth-child(even) {
  align-self: flex-end;
}

.service-cards__item:nth-child(2) .service-cards__row {
  flex-direction: row-reverse;
}

@media (max-width: 768px) {
  .service-cards__item {
    align-self: center !important;
    max-width: 100% !important;
  }
}
.service-cards__image-column {
  display: flex;
  align-items: center;
  justify-content: center;
}

.service-cards__image {
  width: 100%;
  max-width: 180px;
  object-fit: contain;
}
.service-cards__image .service-cards__item:nth-child(2) .service-cards__row {
  flex-direction: row-reverse;
}

/* benefits */
.benefits {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  max-width: 980px;
  margin: 0 auto;
  padding: 80px 8%;
  background-color: white;
}

.benefits__card {
  background-color: white;
  padding: 0 32px;
  min-height: 180px;
  border-left: 1px solid #d7e8dd;
}

.benefits__card:first-child {
  border-left: none;
  padding-left: 0;
}

.benefits__icon {
  width: auto;
  height: auto;
  margin-bottom: 18px;
  background-color: transparent;
  color: #1f5c2e;
  font-size: 16px;
}

.benefits__card-title {
  font-size: 18px;
  margin-bottom: 12px;
  color: #12391f;
}

.benefits__card-text {
  max-width: 220px;
  font-size: 13px;
  line-height: 1.6;
  color: #31593a;
}

.benefits__header {
  margin: 25px;
}

.benefits__intro {
  margin: 25px;
  max-width: 500px;
}

@media (max-width: 768px) {
  .benefits {
    grid-template-columns: 1fr;
    gap: 28px;
    padding: 55px 6%;
  }
}
.benefits__card {
  border-left: none;
  border-top: 1px solid #d7e8dd;
  padding: 28px 0 0;
}

.benefits__card:first-child {
  border-top: none;
}

.benefits__card-text {
  max-width: none;
}

/* RESPONSIVE */
@media (max-width: 768px) {
  .service-cards {
    padding: 30px 6% 60px;
  }
  .service-cards__item {
    max-width: 100% !important;
  }
  .service-cards__image-column {
    padding: 20px 20px 0;
  }
  .benefits {
    grid-template-columns: 1fr;
    padding: 55px 6%;
  }
}
/* responsive */
@media (max-width: 480px) {
  .service-cards__body {
    padding: 22px;
  }
}
.testimonial__content {
  display: grid;
  grid-template-columns: 0.7fr 1.3fr;
  gap: 32px;
  align-items: stretch;
  border-radius: 18px;
}

.testimonial__slide {
  min-height: 260px;
  padding: 34px;
  background-color: #ffffff;
  color: #12391f;
  border: 1px solid #d7e8dd;
  border-radius: 14px;
}

.testimonial__items {
  display: flex;
  flex-direction: column;
  gap: 0px;
}

.testimonial__item {
  padding: 40px;
  background-color: white;
  border: 0;
  color: #12391f;
  text-align: left;
  margin: 0;
}

.testimonial__item--active {
  background-color: #c8f8d9;
  border-color: #1f5c2e;
  border-radius: 18px;
}

.testimonial__slide.hr {
  color: #12391f;
  background-color: white;
}

@media (max-width: 768px) {
  .testimonial__content {
    grid-template-columns: 1fr;
  }
}
.testimonial__items {
  order: 1;
}

.testimonial__carousel {
  order: 2;
}

/* RESPONSIVE */
@media (max-width: 768px) {
  .testimonial__content {
    grid-template-columns: 1fr;
  }
  .testimonial__carousel-image {
    height: 260px;
  }
}
.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 22px 8%;
}

.header__logo {
  width: 90px;
}

.header__menu {
  display: flex;
  align-items: center;
  gap: 28px;
  list-style: none;
  margin: 0;
}

.header__menu-item {
  font-size: 14px;
  font-weight: 600;
  color: #174b28;
  cursor: pointer;
}

.header__menu-item:last-child {
  background-color: #1f5c2e;
  color: white;
  padding: 9px 18px;
  border-radius: 20px;
}

/* responsive */
@media (max-width: 768px) {
  .header {
    padding: 18px 6%;
  }
  .header__menu {
    gap: 12px;
  }
  .header__menu-item {
    font-size: 12px;
  }
  .header__menu-item:last-child {
    padding: 8px 12px;
  }
}
/* responsive */
@media (max-width: 480px) {
  .header {
    flex-direction: column;
    gap: 16px;
  }
  .header__menu {
    flex-direction: column;
    padding-left: 0;
  }
}
.hero {
  display: grid;
  grid-template-columns: 1fr 1fr;
  align-items: center;
  min-height: 520px;
  padding: 70px 8%;
  gap: 40px;
  border-radius: 18px;
}

.hero__title {
  max-width: 520px;
  font-size: 56px;
  line-height: 1;
  font-weight: 700;
  color: #12391f;
  margin-bottom: 20px;
}

.hero__subtitle {
  max-width: 420px;
  font-size: 18px;
  line-height: 1.5;
  font-weight: 400;
  color: #2f5e3b;
  margin-bottom: 28px;
}

/* SERVICES */
.services {
  padding: 70px 8% 40px;
  text-align: center;
}

.services__label {
  font-size: 14px;
  color: #1f5c2e;
  margin-bottom: 12px;
}

.services__title {
  max-width: 600px;
  margin: 0 auto 14px;
  font-size: 34px;
  line-height: 1.2;
  color: #12391f;
}

.services__description {
  max-width: 480px;
  margin: 0 auto 24px;
  font-size: 16px;
  font-weight: 400;
  color: #3a6844;
}

/* imagen */
.feature-image {
  padding: 40px 8%;
}

.feature-image__img {
  width: 100%;
  height: 420px;
  object-fit: cover;
}

/* imagen */
.feature-image {
  padding: 40px 0 80px;
}

.feature-image__img {
  width: 100%;
}

/* DESCRIPTION */
.description {
  text-align: center;
  padding: 70px 8%;
}

.description__title {
  max-width: 620px;
  margin: 0 auto 24px;
  font-size: 30px;
  color: #12391f;
}

/*  */
.dark-feature {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 40px;
  align-items: center;
  padding: 70px 8%;
  background-color: #1f5c2e;
  color: white;
  border-radius: 18px;
}

.dark-feature__title {
  font-size: 34px;
  margin-bottom: 16px;
}

.dark-feature__text {
  max-width: 440px;
  line-height: 1.6;
}

.dark-feature__image {
  width: 100%;
  height: 320px;
  object-fit: cover;
  border-radius: 18px;
}

@media (max-width: 768px) {
  .dark-feature {
    grid-template-columns: 1fr;
  }
}
/* responsive */
@media (max-width: 768px) {
  .hero {
    grid-template-columns: 1fr;
    min-height: auto;
    padding: 50px 6%;
    text-align: left;
  }
  .hero__title {
    font-size: 38px;
  }
  .hero__subtitle {
    font-size: 16px;
  }
  .hero__image {
    width: 260px;
  }
  .hero__image .services,
  .hero__image .testimonial,
  .hero__image .description {
    padding: 55px 6%;
  }
}
.services__title,
.testimonial__title,
.benefits__title {
  font-size: 28px;
}

/* responsive */
@media (max-width: 480px) {
  .hero__title {
    font-size: 32px;
  }
  .services__title,
  .testimonial__title,
  .benefits__title,
  .description__title {
    font-size: 24px;
  }
}
/* FOOTER */
.footer {
  display: grid;
  grid-template-columns: 1.5fr 1fr;
  gap: 40px;
  padding: 60px 8%;
  background-color: #1f5c2e;
  color: white;
}

.footer__logo {
  width: 90px;
  margin-bottom: 20px;
}

.footer__text {
  max-width: 520px;
  font-size: 14px;
  line-height: 1.6;
}

.footer__content {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  gap: 28px;
}

.footer__services-title {
  margin-bottom: 16px;
}

.footer__button {
  border-radius: 20px;
  padding: 8px 22px;
}

.footer__rights {
  font-size: 14px;
  font-weight: 400;
}

/* RESPONSIVE */
@media (max-width: 768px) {
  .footer {
    grid-template-columns: 1fr;
    padding: 45px 6%;
  }
}

/*# sourceMappingURL=styles.cs.map */
