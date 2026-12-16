#pragma once
#include<string>
#include<functional>

class InputVariant
{
private:
	std::string commandName;
	std::function<void(bool*)> Ifunc;
public:
	std::string GetCommandName();
	InputVariant(std::string name, std::function<void(bool*)> ifunc);
	void Execute(bool* inputin);
};

