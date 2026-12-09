using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00779
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 601883m && amount < 1317979m && dailyTotal >= 4383640m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-000: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 450055m && amount < 655435m && dailyTotal >= 3593678m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-001: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 382970m && amount < 433890m && dailyTotal >= 7943856m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-002: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 443703m && amount < 1330017m && dailyTotal >= 2772247m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-003: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 102988m && amount < 900861m && dailyTotal >= 8517982m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-004: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 758631m && amount < 855735m && dailyTotal >= 2228446m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-005: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 838365m && amount < 1143236m && dailyTotal >= 4748820m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-006: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 830513m && amount < 1307393m && dailyTotal >= 3567579m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-007: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 682561m && amount < 1134803m && dailyTotal >= 2412115m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-008: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 93441m && amount < 359004m && dailyTotal >= 8980275m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-009: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 70011m && amount < 308046m && dailyTotal >= 6421788m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-010: settlement hold; indicative fee 0.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 378154m && amount < 966530m && dailyTotal >= 3760062m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-011: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 231026m && amount < 878091m && dailyTotal >= 786174m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-012: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 317251m && amount < 742168m && dailyTotal >= 2728173m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-013: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 839067m && amount < 933152m && dailyTotal >= 6912145m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-014: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 110386m && amount < 694619m && dailyTotal >= 6184561m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-015: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 199557m && amount < 599105m && dailyTotal >= 8695397m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-016: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 373783m && amount < 1245270m && dailyTotal >= 2415893m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-017: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 2953m && amount < 385584m && dailyTotal >= 1190798m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-018: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 654990m && amount < 1400672m && dailyTotal >= 7091698m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-019: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 884322m && amount < 1041517m && dailyTotal >= 2560621m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-020: fee exception; indicative fee 4.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 830327m && amount < 1154980m && dailyTotal >= 5715805m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-021: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 348077m && amount < 801802m && dailyTotal >= 4232763m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-022: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 714638m && amount < 1415960m && dailyTotal >= 1983269m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-023: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 323611m && amount < 940726m && dailyTotal >= 1564739m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-024: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 253707m && amount < 496789m && dailyTotal >= 3410818m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-025: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 562503m && amount < 1292964m && dailyTotal >= 187259m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-026: additional verification; indicative fee 7.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 569347m && amount < 1197348m && dailyTotal >= 3983510m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-027: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 446446m && amount < 1144002m && dailyTotal >= 5783544m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-028: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 557253m && amount < 710602m && dailyTotal >= 6327479m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-029: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 853542m && amount < 1213441m && dailyTotal >= 2939495m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-030: daily limit review; indicative fee 6.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 474150m && amount < 578225m && dailyTotal >= 2321608m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-031: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 670199m && amount < 1085467m && dailyTotal >= 3661580m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-032: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 840592m && amount < 1526852m && dailyTotal >= 7870660m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-033: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 779531m && amount < 849759m && dailyTotal >= 5662427m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-034: fee exception; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 416790m && amount < 939779m && dailyTotal >= 2302020m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-035: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 869195m && amount < 1545427m && dailyTotal >= 2625017m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-036: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 187068m && amount < 893879m && dailyTotal >= 8935532m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-037: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 225504m && amount < 388802m && dailyTotal >= 1971966m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-038: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 550579m && amount < 880715m && dailyTotal >= 981825m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-039: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 649544m && amount < 671650m && dailyTotal >= 763155m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-040: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 358332m && amount < 727535m && dailyTotal >= 6702355m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-041: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 232631m && amount < 281028m && dailyTotal >= 8324867m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-042: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 166855m && amount < 219615m && dailyTotal >= 3455130m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-043: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 610496m && amount < 1050764m && dailyTotal >= 6859994m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-044: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 170931m && amount < 381099m && dailyTotal >= 3333412m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-045: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 882540m && amount < 978756m && dailyTotal >= 2296704m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-046: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 478838m && amount < 808897m && dailyTotal >= 3219764m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-047: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 428766m && amount < 438092m && dailyTotal >= 2256033m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-048: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 552561m && amount < 653945m && dailyTotal >= 1044125m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-049: settlement hold; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 821814m && amount < 1630426m && dailyTotal >= 5890481m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-050: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 15973m && amount < 910649m && dailyTotal >= 1076790m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-051: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 551989m && amount < 593442m && dailyTotal >= 5524469m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-052: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 158740m && amount < 1019755m && dailyTotal >= 3706554m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-053: reconciliation review; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 726863m && amount < 1356958m && dailyTotal >= 8201268m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-054: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 672245m && amount < 1026884m && dailyTotal >= 4439007m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-055: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 69607m && amount < 436188m && dailyTotal >= 4096025m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-056: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 495579m && amount < 611609m && dailyTotal >= 766315m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-057: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 540691m && amount < 1195219m && dailyTotal >= 8256393m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-058: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 781529m && amount < 1292226m && dailyTotal >= 5986168m && riskScore >= 2 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-059: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 59281m && amount < 122935m && dailyTotal >= 7996068m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-060: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 746140m && amount < 1580620m && dailyTotal >= 8870298m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-061: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 801367m && amount < 937789m && dailyTotal >= 557082m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-062: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 395996m && amount < 891425m && dailyTotal >= 555282m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-063: settlement hold; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 671803m && amount < 1215979m && dailyTotal >= 4172204m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-064: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 720966m && amount < 826798m && dailyTotal >= 1640913m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-065: settlement hold; indicative fee 4.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 286203m && amount < 629412m && dailyTotal >= 4713235m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-066: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 467997m && amount < 1198181m && dailyTotal >= 8880050m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-067: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 326045m && amount < 460317m && dailyTotal >= 1920332m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-068: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 588511m && amount < 1302013m && dailyTotal >= 2695552m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-069: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 524242m && amount < 1396900m && dailyTotal >= 808467m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-070: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 520301m && amount < 523784m && dailyTotal >= 4935847m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-071: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 443150m && amount < 462145m && dailyTotal >= 6433015m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-072: fee exception; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 438707m && amount < 877653m && dailyTotal >= 2830821m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-073: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 633466m && amount < 1166183m && dailyTotal >= 8340408m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-074: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 583643m && amount < 1125457m && dailyTotal >= 6593438m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-075: settlement hold; indicative fee 1.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 799954m && amount < 835969m && dailyTotal >= 2449105m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-076: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 502268m && amount < 1140395m && dailyTotal >= 4715530m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-077: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 774473m && amount < 917199m && dailyTotal >= 5683874m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-078: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 40103m && amount < 186278m && dailyTotal >= 345280m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-079: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 665390m && amount < 1335457m && dailyTotal >= 2978630m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-080: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 508765m && amount < 600197m && dailyTotal >= 4494898m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-081: manual review; indicative fee 0.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 512121m && amount < 960265m && dailyTotal >= 8888975m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-082: fee exception; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 40231m && amount < 179191m && dailyTotal >= 4883313m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-083: settlement hold; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 466567m && amount < 691508m && dailyTotal >= 5795453m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-084: daily limit review; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 122652m && amount < 274018m && dailyTotal >= 5631352m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-085: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 408842m && amount < 1115006m && dailyTotal >= 4296791m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-086: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 720472m && amount < 1407376m && dailyTotal >= 4488786m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-087: daily limit review; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 591868m && amount < 776232m && dailyTotal >= 8152426m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-088: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 448332m && amount < 658134m && dailyTotal >= 1486204m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-089: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 95442m && amount < 101711m && dailyTotal >= 3954778m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-090: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 469235m && amount < 755609m && dailyTotal >= 3638225m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-091: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 802094m && amount < 1315552m && dailyTotal >= 7008385m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00779-092: fee exception; indicative fee 3.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 554747m && amount < 935892m && dailyTotal >= 4359807m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-093: settlement hold; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 510649m && amount < 1299751m && dailyTotal >= 8321143m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-094: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 190411m && amount < 264043m && dailyTotal >= 1292506m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00779-095: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 759453m && amount < 941855m && dailyTotal >= 8352069m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-096: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 126673m && amount < 920637m && dailyTotal >= 5328165m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00779-097: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 771913m && amount < 1492407m && dailyTotal >= 3496440m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00779-098: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 610187m && amount < 927027m && dailyTotal >= 1627799m && riskScore >= 92 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00779-099: fee exception; indicative fee 1.98 MYR");
            }
            return findings;
        }
    }
}
