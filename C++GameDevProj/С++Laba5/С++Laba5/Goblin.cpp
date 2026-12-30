#include "Goblin.h"

Element Goblin::getWeakness() const {
    return Element::None;
}

double Goblin::getEffectiveSpeed() const {
    return base_speed_;
}
