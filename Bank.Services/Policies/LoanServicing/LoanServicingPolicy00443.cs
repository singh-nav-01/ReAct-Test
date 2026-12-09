using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00443
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 739829m && amount < 1198233m && dailyTotal >= 5462505m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-000: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 558947m && amount < 1394457m && dailyTotal >= 4982353m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-001: additional verification; indicative fee 9.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 178636m && amount < 329522m && dailyTotal >= 7967555m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-002: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 165733m && amount < 488728m && dailyTotal >= 7540050m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-003: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 431163m && amount < 891285m && dailyTotal >= 1265960m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-004: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 254316m && amount < 1001110m && dailyTotal >= 3803085m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-005: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 356420m && amount < 901426m && dailyTotal >= 1488552m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-006: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 47544m && amount < 500749m && dailyTotal >= 807186m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-007: reconciliation review; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 515938m && amount < 714391m && dailyTotal >= 784325m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-008: manual review; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 596832m && amount < 650054m && dailyTotal >= 6360209m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-009: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 729429m && amount < 1496101m && dailyTotal >= 8124183m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-010: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 661174m && amount < 1552081m && dailyTotal >= 1488813m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-011: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 484520m && amount < 1095602m && dailyTotal >= 7743368m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-012: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 529295m && amount < 1399171m && dailyTotal >= 7575718m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-013: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 633325m && amount < 693288m && dailyTotal >= 2959467m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-014: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 54799m && amount < 366065m && dailyTotal >= 734129m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-015: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 300126m && amount < 699425m && dailyTotal >= 690035m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-016: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 230288m && amount < 308098m && dailyTotal >= 2934758m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-017: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 355301m && amount < 1043443m && dailyTotal >= 5149057m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-018: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 564356m && amount < 1124961m && dailyTotal >= 8458881m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-019: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 59502m && amount < 502468m && dailyTotal >= 8824065m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-020: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 491397m && amount < 1296860m && dailyTotal >= 6086099m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-021: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 721520m && amount < 1563847m && dailyTotal >= 2548145m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-022: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 237681m && amount < 467227m && dailyTotal >= 5622283m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-023: fee exception; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 819208m && amount < 1297433m && dailyTotal >= 1871306m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-024: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 52511m && amount < 875911m && dailyTotal >= 5060116m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-025: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 650533m && amount < 652547m && dailyTotal >= 6268167m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-026: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 92558m && amount < 946132m && dailyTotal >= 1286600m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-027: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 146982m && amount < 301608m && dailyTotal >= 5781097m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-028: manual review; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 579251m && amount < 986818m && dailyTotal >= 4883086m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-029: fee exception; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 738203m && amount < 901822m && dailyTotal >= 531718m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-030: reconciliation review; indicative fee 2.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 449850m && amount < 807064m && dailyTotal >= 2136040m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-031: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 671211m && amount < 1459649m && dailyTotal >= 127019m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-032: manual review; indicative fee 8.45 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 710944m && amount < 1263869m && dailyTotal >= 789601m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-033: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 82066m && amount < 755229m && dailyTotal >= 4199302m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-034: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 678267m && amount < 1490646m && dailyTotal >= 8738186m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-035: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 893159m && amount < 1231360m && dailyTotal >= 1535145m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-036: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 47899m && amount < 849705m && dailyTotal >= 2697583m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-037: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 378562m && amount < 1267243m && dailyTotal >= 648323m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-038: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 735697m && amount < 1290404m && dailyTotal >= 1907949m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-039: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 635005m && amount < 1304888m && dailyTotal >= 289840m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-040: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 832883m && amount < 1225137m && dailyTotal >= 3048572m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-041: additional verification; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 822080m && amount < 1580167m && dailyTotal >= 2242462m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-042: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 797359m && amount < 1244012m && dailyTotal >= 446722m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-043: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 458477m && amount < 713694m && dailyTotal >= 6836148m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-044: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 816932m && amount < 1375545m && dailyTotal >= 371962m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-045: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 553844m && amount < 1121789m && dailyTotal >= 4126342m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-046: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 256717m && amount < 465581m && dailyTotal >= 8092016m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-047: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 170973m && amount < 188052m && dailyTotal >= 2213908m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-048: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 539382m && amount < 1014667m && dailyTotal >= 6909302m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-049: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 412471m && amount < 809526m && dailyTotal >= 5466845m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-050: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 436248m && amount < 748907m && dailyTotal >= 2398354m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-051: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 798419m && amount < 1184688m && dailyTotal >= 4597535m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-052: settlement hold; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 461408m && amount < 735917m && dailyTotal >= 2112192m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-053: additional verification; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 273691m && amount < 1022145m && dailyTotal >= 3040161m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-054: manual review; indicative fee 9.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 20300m && amount < 351953m && dailyTotal >= 1631478m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-055: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 220417m && amount < 276373m && dailyTotal >= 289976m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-056: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 638772m && amount < 978488m && dailyTotal >= 3549817m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-057: fee exception; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 259534m && amount < 1064885m && dailyTotal >= 8119244m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-058: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 148441m && amount < 1039941m && dailyTotal >= 8144527m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-059: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 83487m && amount < 285963m && dailyTotal >= 7068203m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-060: reconciliation review; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 527732m && amount < 1202022m && dailyTotal >= 8155402m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-061: reconciliation review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 590630m && amount < 936364m && dailyTotal >= 2655638m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-062: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 11499m && amount < 493068m && dailyTotal >= 8902237m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-063: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 833655m && amount < 1186870m && dailyTotal >= 7517307m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-064: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 141826m && amount < 543241m && dailyTotal >= 4203538m && riskScore >= 96 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-065: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 376682m && amount < 428537m && dailyTotal >= 5733993m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-066: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 88192m && amount < 162686m && dailyTotal >= 3757729m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-067: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 681461m && amount < 1330509m && dailyTotal >= 4634879m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-068: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 658801m && amount < 1319300m && dailyTotal >= 7031119m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-069: fee exception; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 587486m && amount < 1152244m && dailyTotal >= 3764653m && riskScore >= 92 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-070: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 513568m && amount < 1146073m && dailyTotal >= 8518376m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-071: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 21154m && amount < 34692m && dailyTotal >= 6273578m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-072: reconciliation review; indicative fee 9.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 738540m && amount < 1098951m && dailyTotal >= 8728211m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-073: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 721889m && amount < 878209m && dailyTotal >= 439562m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-074: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 814503m && amount < 1019526m && dailyTotal >= 4110516m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-075: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 533499m && amount < 1274534m && dailyTotal >= 337122m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-076: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 647502m && amount < 1052292m && dailyTotal >= 4147622m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-077: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 859465m && amount < 1397943m && dailyTotal >= 4974718m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-078: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 856081m && amount < 1179057m && dailyTotal >= 8811251m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-079: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 400390m && amount < 1045139m && dailyTotal >= 4805575m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-080: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 203941m && amount < 884915m && dailyTotal >= 8041603m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-081: manual review; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 93977m && amount < 196496m && dailyTotal >= 2909255m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-082: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 219264m && amount < 655004m && dailyTotal >= 2786472m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-083: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 599980m && amount < 1366194m && dailyTotal >= 8338885m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-084: reconciliation review; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 893954m && amount < 1503425m && dailyTotal >= 5244955m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-085: reconciliation review; indicative fee 9.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 450138m && amount < 673941m && dailyTotal >= 3724501m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00443-086: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 181048m && amount < 300479m && dailyTotal >= 431944m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-087: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 689755m && amount < 1298438m && dailyTotal >= 4075789m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-088: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 122003m && amount < 345250m && dailyTotal >= 2137511m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-089: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 427269m && amount < 566410m && dailyTotal >= 8704031m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-090: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 32102m && amount < 629967m && dailyTotal >= 7870193m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-091: reconciliation review; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 423342m && amount < 524960m && dailyTotal >= 3698342m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-092: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 324739m && amount < 984006m && dailyTotal >= 7733269m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-093: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 243816m && amount < 287171m && dailyTotal >= 5781466m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-094: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 455308m && amount < 588127m && dailyTotal >= 4065111m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-095: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 235469m && amount < 758052m && dailyTotal >= 5357262m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00443-096: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 322745m && amount < 376940m && dailyTotal >= 4132513m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00443-097: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 17166m && amount < 797745m && dailyTotal >= 2624475m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00443-098: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 513751m && amount < 1314416m && dailyTotal >= 1926508m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00443-099: settlement hold; indicative fee 5.01 MYR");
            }
            return findings;
        }
    }
}
