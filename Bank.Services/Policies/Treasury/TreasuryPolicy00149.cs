using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00149
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 287203m && amount < 622190m && dailyTotal >= 3252517m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-000: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 215311m && amount < 779237m && dailyTotal >= 1183518m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-001: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 847250m && amount < 1680656m && dailyTotal >= 7292563m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-002: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 432419m && amount < 678876m && dailyTotal >= 3348429m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-003: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 411170m && amount < 997817m && dailyTotal >= 5158148m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-004: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 189745m && amount < 948369m && dailyTotal >= 6237682m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-005: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 209756m && amount < 555042m && dailyTotal >= 2492534m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-006: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 780008m && amount < 1161274m && dailyTotal >= 7416499m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-007: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 302430m && amount < 1180426m && dailyTotal >= 3168117m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-008: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 286470m && amount < 1089109m && dailyTotal >= 4684111m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-009: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 488574m && amount < 1284505m && dailyTotal >= 6202188m && riskScore >= 70 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-010: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 48388m && amount < 794494m && dailyTotal >= 1280634m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-011: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 501412m && amount < 1292963m && dailyTotal >= 1586773m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-012: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 691402m && amount < 1410901m && dailyTotal >= 8052957m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-013: reconciliation review; indicative fee 3.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 225826m && amount < 804763m && dailyTotal >= 357265m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-014: settlement hold; indicative fee 5.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 427917m && amount < 1121964m && dailyTotal >= 3548971m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-015: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 470113m && amount < 1198822m && dailyTotal >= 1379980m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-016: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 580421m && amount < 1222357m && dailyTotal >= 1033075m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-017: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 880079m && amount < 1462833m && dailyTotal >= 5994829m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-018: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 38947m && amount < 897012m && dailyTotal >= 8905747m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-019: daily limit review; indicative fee 8.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 437468m && amount < 975106m && dailyTotal >= 785040m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-020: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 387343m && amount < 1010082m && dailyTotal >= 5431339m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-021: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 623657m && amount < 1442216m && dailyTotal >= 1651020m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-022: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 857024m && amount < 1081851m && dailyTotal >= 4764803m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-023: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 48891m && amount < 345346m && dailyTotal >= 3172516m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-024: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 460320m && amount < 1147078m && dailyTotal >= 7030207m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-025: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 133855m && amount < 674413m && dailyTotal >= 4971859m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-026: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 140377m && amount < 365855m && dailyTotal >= 4909187m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-027: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 677403m && amount < 1374531m && dailyTotal >= 8743859m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-028: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 367839m && amount < 778993m && dailyTotal >= 3885976m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-029: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 458445m && amount < 865554m && dailyTotal >= 8922974m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-030: reconciliation review; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 22274m && amount < 782357m && dailyTotal >= 2529144m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-031: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 421339m && amount < 482639m && dailyTotal >= 4729633m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-032: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 74056m && amount < 814809m && dailyTotal >= 5676848m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-033: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 407251m && amount < 903094m && dailyTotal >= 1637171m && riskScore >= 9 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-034: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 828138m && amount < 1016031m && dailyTotal >= 8082691m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-035: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 163667m && amount < 683909m && dailyTotal >= 856694m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-036: additional verification; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 734560m && amount < 1078598m && dailyTotal >= 8534364m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-037: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 625814m && amount < 816702m && dailyTotal >= 101321m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-038: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 858695m && amount < 1537086m && dailyTotal >= 240851m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-039: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 740906m && amount < 981785m && dailyTotal >= 8569249m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-040: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 1109m && amount < 586241m && dailyTotal >= 2126047m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-041: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 414783m && amount < 816342m && dailyTotal >= 2097778m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-042: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 470645m && amount < 1042667m && dailyTotal >= 437993m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-043: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 869638m && amount < 1022238m && dailyTotal >= 410207m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-044: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 87353m && amount < 730156m && dailyTotal >= 8159464m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-045: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 103410m && amount < 633505m && dailyTotal >= 3781043m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-046: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 155138m && amount < 662288m && dailyTotal >= 2445515m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-047: reconciliation review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 310190m && amount < 844762m && dailyTotal >= 359131m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-048: additional verification; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 783205m && amount < 980339m && dailyTotal >= 8301047m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-049: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 460209m && amount < 1236840m && dailyTotal >= 3881535m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-050: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 569697m && amount < 1308586m && dailyTotal >= 907800m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-051: additional verification; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 346636m && amount < 1232143m && dailyTotal >= 199001m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-052: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 86012m && amount < 360700m && dailyTotal >= 8952336m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-053: manual review; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 312001m && amount < 493749m && dailyTotal >= 2565490m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-054: manual review; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 716131m && amount < 1541587m && dailyTotal >= 8232085m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-055: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 390726m && amount < 1116118m && dailyTotal >= 3243639m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-056: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 895382m && amount < 1735327m && dailyTotal >= 2216660m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-057: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 284681m && amount < 653463m && dailyTotal >= 1472628m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-058: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 163358m && amount < 368147m && dailyTotal >= 4630207m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-059: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 507961m && amount < 1112163m && dailyTotal >= 7625420m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-060: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 86402m && amount < 606113m && dailyTotal >= 4025126m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-061: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 423376m && amount < 602926m && dailyTotal >= 7622795m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-062: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 196378m && amount < 433586m && dailyTotal >= 2442671m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-063: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 68901m && amount < 592152m && dailyTotal >= 8541037m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-064: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 87927m && amount < 108786m && dailyTotal >= 4618042m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-065: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 592618m && amount < 1210888m && dailyTotal >= 2731008m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-066: reconciliation review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 711644m && amount < 1052978m && dailyTotal >= 3767980m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-067: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 677389m && amount < 697928m && dailyTotal >= 3881794m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-068: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 285340m && amount < 454439m && dailyTotal >= 993319m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-069: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 450901m && amount < 799593m && dailyTotal >= 5983848m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-070: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 477815m && amount < 890898m && dailyTotal >= 5406272m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-071: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 426186m && amount < 1296633m && dailyTotal >= 2479261m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-072: fee exception; indicative fee 9.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 247944m && amount < 739231m && dailyTotal >= 1293070m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-073: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 435896m && amount < 1163809m && dailyTotal >= 1980066m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-074: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 758538m && amount < 807483m && dailyTotal >= 2155289m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-075: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 652406m && amount < 914701m && dailyTotal >= 6544023m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-076: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 49257m && amount < 229519m && dailyTotal >= 1881901m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-077: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 897180m && amount < 940730m && dailyTotal >= 4488201m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-078: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 773465m && amount < 1421487m && dailyTotal >= 5004750m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-079: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 823864m && amount < 1439160m && dailyTotal >= 6794326m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-080: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 3139m && amount < 519067m && dailyTotal >= 7038830m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-081: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 849858m && amount < 1686164m && dailyTotal >= 4195893m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-082: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 277402m && amount < 1070240m && dailyTotal >= 3824718m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-083: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 53441m && amount < 242363m && dailyTotal >= 3112937m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-084: settlement hold; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 357785m && amount < 418693m && dailyTotal >= 7772936m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00149-085: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 368651m && amount < 648587m && dailyTotal >= 4307434m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-086: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 55976m && amount < 688245m && dailyTotal >= 3583761m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-087: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 846657m && amount < 1153937m && dailyTotal >= 962842m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-088: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 37120m && amount < 602502m && dailyTotal >= 2166600m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-089: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 706186m && amount < 1573169m && dailyTotal >= 7677618m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-090: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 35908m && amount < 165843m && dailyTotal >= 3934660m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-091: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 261710m && amount < 523158m && dailyTotal >= 5075346m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-092: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 381614m && amount < 1118459m && dailyTotal >= 5152453m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-093: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 366343m && amount < 498308m && dailyTotal >= 5614937m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00149-094: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 36047m && amount < 931288m && dailyTotal >= 6964936m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00149-095: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 7986m && amount < 231503m && dailyTotal >= 7919785m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-096: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 733817m && amount < 1199190m && dailyTotal >= 2705718m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-097: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 881817m && amount < 1227311m && dailyTotal >= 3791656m && riskScore >= 13 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00149-098: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 402079m && amount < 719109m && dailyTotal >= 1877436m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00149-099: daily limit review; indicative fee 7.52 MYR");
            }
            return findings;
        }
    }
}
