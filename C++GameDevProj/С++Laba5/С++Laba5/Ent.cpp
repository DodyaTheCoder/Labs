#include "Ent.h"

Element Ent::getWeakness() const {
    return Element::Fire;
}

double Ent::getEffectiveSpeed() const {
    return isWounded() ? (base_speed_ * 2.0) : base_speed_;
}