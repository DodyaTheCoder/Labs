#include "Slime.h"

Element Slime::getWeakness() const {
    return Element::Lightning;
}

double Slime::getEffectiveSpeed() const {
    return isWounded() ? (base_speed_ * 0.5) : base_speed_;
}
