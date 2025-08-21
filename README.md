# 📧 MailSenderGmail

Aplicação **.NET 8 Console** para envio automático de e-mails utilizando o **SMTP do Gmail**.  
Os destinatários e assuntos são lidos de um **CSV simples** (`email,subject`), enquanto o corpo e o anexo padrão vêm do `.env`.

---

## ✨ Funcionalidades

- Envio de e-mails via **SMTP do Gmail** com App Password  
- Leitura de **CSV configurável** (`email,subject`)  
- Corpo padrão configurável via `.env`  
- Suporte a anexo único para todos os envios (via `.env`)  
- Variáveis de ambiente no `.env` (não versionado)  

---

## 📂 Estrutura do projeto

```
MailSenderGmail/
│── Program.cs
│── emails.csv         # lista de e-mails (exemplo)
│── .env               # suas credenciais e configs (NÃO versionar)
│── .env.example       # modelo para outros devs
│── README.md
```

---

## ⚙️ Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)  
- Conta Google com **Verificação em duas etapas (2FA)** habilitada  
- Senha de aplicativo (App Password) criada no [Painel de segurança do Google](https://myaccount.google.com/security)

---

## 🔑 Configuração

### 1. Criar `.env`

```ini
GMAIL_USERNAME=seuemail@gmail.com
GMAIL_APP_PASSWORD=abcd efgh ijkl mnop
FROM_NAME=Seu nome aqui
DEFAULT_BODY=Sua mensagem.
ATTACHMENT_PATH=anexos/teste.pdf
CSV_FILE_PATH=emails.csv
```

### 2. Criar `emails.csv`

```csv
email,subject
cliente1@exemplo.com,Orçamento atualizado
cliente2@exemplo.com,Status do seu pedido
cliente3@exemplo.com,Promoção especial
```

---

## ▶️ Executando

No terminal, dentro da pasta do projeto:

```bash
dotnet run
```

O programa vai ler o caminho do CSV de `CSV_FILE_PATH` no `.env`.

---

## 📦 Dependências

- [MailKit](https://github.com/jstedfast/MailKit) – envio de e-mails via SMTP  
- [MimeKit](https://github.com/jstedfast/MimeKit) – construção de mensagens MIME  
- [DotNetEnv](https://github.com/tonerdo/dotnet-env) – leitura do `.env`

---

## 🛡️ Segurança

- O `.env` está listado no `.gitignore` e **não deve ser versionado**.  
- Use sempre **App Passwords do Gmail**, nunca sua senha normal.  
- Em produção (CI/CD, servidor, Docker), configure variáveis de ambiente do sistema.  

---

## 📜 Licença

Este projeto é distribuído sob a licença MIT.  
