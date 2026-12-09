using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00616
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 850720m && amount < 1020917m && dailyTotal >= 3009115m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-000: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 826610m && amount < 1056838m && dailyTotal >= 6001508m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-001: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 787947m && amount < 1166524m && dailyTotal >= 4860871m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-002: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 366828m && amount < 644557m && dailyTotal >= 916004m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-003: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 312080m && amount < 736725m && dailyTotal >= 5368718m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-004: fee exception; indicative fee 3.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 166759m && amount < 850323m && dailyTotal >= 5143972m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-005: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 408132m && amount < 759238m && dailyTotal >= 8469252m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-006: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 658260m && amount < 1169025m && dailyTotal >= 154372m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-007: settlement hold; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 70703m && amount < 546263m && dailyTotal >= 4415627m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-008: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 480938m && amount < 880454m && dailyTotal >= 8047348m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-009: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 540157m && amount < 669619m && dailyTotal >= 6049016m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-010: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 364914m && amount < 627446m && dailyTotal >= 6029986m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-011: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 432299m && amount < 769023m && dailyTotal >= 6751313m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-012: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 416657m && amount < 907396m && dailyTotal >= 6934779m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-013: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 488563m && amount < 643408m && dailyTotal >= 96293m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-014: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 726139m && amount < 1070258m && dailyTotal >= 342219m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-015: settlement hold; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 241000m && amount < 764370m && dailyTotal >= 1629681m && riskScore >= 28 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-016: fee exception; indicative fee 7.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 796905m && amount < 857752m && dailyTotal >= 5904475m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-017: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 895622m && amount < 1745090m && dailyTotal >= 3296605m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-018: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 230621m && amount < 979706m && dailyTotal >= 5654929m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-019: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 44479m && amount < 544349m && dailyTotal >= 3602707m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-020: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 32525m && amount < 854702m && dailyTotal >= 3959004m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-021: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 163866m && amount < 271052m && dailyTotal >= 2116777m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-022: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 896327m && amount < 931857m && dailyTotal >= 7153532m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-023: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 638344m && amount < 1260820m && dailyTotal >= 5528992m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-024: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 86719m && amount < 688554m && dailyTotal >= 5616302m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-025: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 640393m && amount < 1364120m && dailyTotal >= 6111507m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-026: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 179992m && amount < 952731m && dailyTotal >= 6869298m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-027: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 365239m && amount < 610795m && dailyTotal >= 26786m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-028: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 621352m && amount < 654080m && dailyTotal >= 530277m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-029: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 326461m && amount < 1013372m && dailyTotal >= 2365559m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-030: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 381721m && amount < 1037073m && dailyTotal >= 4460479m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-031: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 623105m && amount < 1442483m && dailyTotal >= 7500933m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-032: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 581063m && amount < 1244764m && dailyTotal >= 764639m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-033: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 495290m && amount < 1275148m && dailyTotal >= 8947662m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-034: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 651176m && amount < 1157365m && dailyTotal >= 1933604m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-035: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 414314m && amount < 959988m && dailyTotal >= 3453043m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-036: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 352039m && amount < 1225038m && dailyTotal >= 5364116m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-037: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 314444m && amount < 751934m && dailyTotal >= 1020789m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-038: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 407547m && amount < 1155063m && dailyTotal >= 5084978m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-039: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 721965m && amount < 1182780m && dailyTotal >= 3659105m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-040: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 413651m && amount < 897672m && dailyTotal >= 1141224m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-041: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 267505m && amount < 633130m && dailyTotal >= 7453467m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-042: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 70623m && amount < 628195m && dailyTotal >= 7643562m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-043: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 143382m && amount < 749496m && dailyTotal >= 7411732m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-044: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 574209m && amount < 635951m && dailyTotal >= 2875843m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-045: manual review; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 75153m && amount < 732768m && dailyTotal >= 8469344m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-046: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 195654m && amount < 827449m && dailyTotal >= 2211715m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-047: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 889366m && amount < 1252818m && dailyTotal >= 2622351m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-048: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 831475m && amount < 1521230m && dailyTotal >= 2912236m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-049: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 131692m && amount < 162236m && dailyTotal >= 2484810m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-050: manual review; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 429507m && amount < 960648m && dailyTotal >= 6341332m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-051: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 849366m && amount < 982128m && dailyTotal >= 2056384m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-052: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 754544m && amount < 1443468m && dailyTotal >= 4507024m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-053: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 225119m && amount < 651814m && dailyTotal >= 7016165m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-054: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 335624m && amount < 1190510m && dailyTotal >= 1466591m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-055: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 229927m && amount < 830435m && dailyTotal >= 4007797m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-056: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 604862m && amount < 1205904m && dailyTotal >= 4788802m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-057: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 799757m && amount < 807105m && dailyTotal >= 1663668m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-058: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 357842m && amount < 493525m && dailyTotal >= 1317205m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-059: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 259994m && amount < 874049m && dailyTotal >= 7933947m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-060: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 590601m && amount < 699969m && dailyTotal >= 1774152m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-061: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 184365m && amount < 448915m && dailyTotal >= 7901322m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-062: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 436384m && amount < 1020212m && dailyTotal >= 4688618m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-063: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 788591m && amount < 1248991m && dailyTotal >= 5544540m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-064: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 569111m && amount < 1166061m && dailyTotal >= 478735m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-065: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 701687m && amount < 1502403m && dailyTotal >= 729927m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-066: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 668675m && amount < 1164931m && dailyTotal >= 8722245m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-067: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 373273m && amount < 628955m && dailyTotal >= 6042819m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-068: additional verification; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 209020m && amount < 242400m && dailyTotal >= 6997016m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-069: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 874201m && amount < 1391590m && dailyTotal >= 8666900m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-070: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 258524m && amount < 692419m && dailyTotal >= 5947087m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-071: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 711658m && amount < 962791m && dailyTotal >= 1159860m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-072: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 443778m && amount < 1017161m && dailyTotal >= 2226873m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-073: daily limit review; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 764385m && amount < 1359308m && dailyTotal >= 3531405m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-074: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 64330m && amount < 257853m && dailyTotal >= 5344876m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-075: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 391739m && amount < 764797m && dailyTotal >= 6979184m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-076: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 378376m && amount < 952750m && dailyTotal >= 4393619m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-077: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 60397m && amount < 881329m && dailyTotal >= 7672934m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-078: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 641825m && amount < 992798m && dailyTotal >= 6072364m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-079: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 726979m && amount < 1043370m && dailyTotal >= 6572391m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-080: fee exception; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 226253m && amount < 901215m && dailyTotal >= 5292779m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-081: daily limit review; indicative fee 1.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 189676m && amount < 1024361m && dailyTotal >= 1479166m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-082: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 282953m && amount < 895720m && dailyTotal >= 7051134m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-083: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 179672m && amount < 371988m && dailyTotal >= 958378m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-084: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 302936m && amount < 676708m && dailyTotal >= 964998m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-085: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 781072m && amount < 1017955m && dailyTotal >= 4901079m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-086: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 344593m && amount < 374778m && dailyTotal >= 5228875m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-087: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 646465m && amount < 1455941m && dailyTotal >= 5802573m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-088: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 158073m && amount < 807186m && dailyTotal >= 1138262m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-089: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 206848m && amount < 324833m && dailyTotal >= 1624047m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-090: settlement hold; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 270603m && amount < 943103m && dailyTotal >= 1258617m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-091: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 42750m && amount < 325075m && dailyTotal >= 6004900m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00616-092: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 354231m && amount < 1191728m && dailyTotal >= 3008322m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-093: manual review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 236206m && amount < 792154m && dailyTotal >= 1718214m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-094: manual review; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 373588m && amount < 401098m && dailyTotal >= 3116808m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00616-095: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 763470m && amount < 1136329m && dailyTotal >= 4218792m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-096: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 629890m && amount < 1314791m && dailyTotal >= 7020441m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00616-097: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 554160m && amount < 1223598m && dailyTotal >= 2879127m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00616-098: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 2679m && amount < 233526m && dailyTotal >= 8495765m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00616-099: reconciliation review; indicative fee 7.82 MYR");
            }
            return findings;
        }
    }
}
