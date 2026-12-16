#include "InputVariant.h"

std::string InputVariant::GetCommandName() {
	return commandName;
}

InputVariant::InputVariant(std::string name, std::function<void(bool*)> ifunc) {
	commandName = name;
	Ifunc = ifunc;
}

void InputVariant::Execute(bool* inputin) {
	if (Ifunc) {
		Ifunc(inputin);
	}
}