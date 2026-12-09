using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00235
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 211649m && amount < 941487m && dailyTotal >= 3790766m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-000: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 865047m && amount < 1463278m && dailyTotal >= 8797664m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-001: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 803017m && amount < 1212473m && dailyTotal >= 4840526m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-002: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 234460m && amount < 949229m && dailyTotal >= 7272678m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-003: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 376093m && amount < 664530m && dailyTotal >= 7225694m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-004: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 574684m && amount < 1302259m && dailyTotal >= 1911882m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-005: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 278485m && amount < 1005177m && dailyTotal >= 1333607m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-006: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 534766m && amount < 585706m && dailyTotal >= 6643145m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-007: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 476220m && amount < 1109957m && dailyTotal >= 8265363m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-008: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 558085m && amount < 584010m && dailyTotal >= 3725912m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-009: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 422551m && amount < 1117324m && dailyTotal >= 1947418m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-010: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 404099m && amount < 641191m && dailyTotal >= 587192m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-011: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 667651m && amount < 721672m && dailyTotal >= 1426868m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-012: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 600345m && amount < 1118700m && dailyTotal >= 8101687m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-013: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 897244m && amount < 1334030m && dailyTotal >= 2847813m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-014: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 521813m && amount < 549152m && dailyTotal >= 2689089m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-015: fee exception; indicative fee 5.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 722075m && amount < 1554164m && dailyTotal >= 1103834m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-016: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 218147m && amount < 264216m && dailyTotal >= 43394m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-017: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 397401m && amount < 436027m && dailyTotal >= 5518518m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-018: daily limit review; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 345649m && amount < 1245646m && dailyTotal >= 445100m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-019: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 828265m && amount < 879485m && dailyTotal >= 6629110m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-020: daily limit review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 820603m && amount < 951548m && dailyTotal >= 286206m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-021: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 750302m && amount < 1370558m && dailyTotal >= 3982289m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-022: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 440106m && amount < 1334716m && dailyTotal >= 4355161m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-023: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 56589m && amount < 335089m && dailyTotal >= 4638978m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-024: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 104682m && amount < 688711m && dailyTotal >= 5624510m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-025: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 860367m && amount < 924045m && dailyTotal >= 5777088m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-026: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 174927m && amount < 1066245m && dailyTotal >= 5435502m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-027: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 189241m && amount < 798821m && dailyTotal >= 5264282m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-028: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 393894m && amount < 1084434m && dailyTotal >= 4241417m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-029: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 714684m && amount < 1184338m && dailyTotal >= 3923541m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-030: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 370351m && amount < 1187150m && dailyTotal >= 431469m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-031: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 387211m && amount < 1058412m && dailyTotal >= 2396875m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-032: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 376184m && amount < 632101m && dailyTotal >= 4550549m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-033: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 414351m && amount < 845026m && dailyTotal >= 7377125m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-034: daily limit review; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 802410m && amount < 1645903m && dailyTotal >= 2158330m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-035: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 17212m && amount < 290796m && dailyTotal >= 2771002m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-036: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 574120m && amount < 1077350m && dailyTotal >= 5570788m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-037: daily limit review; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 288554m && amount < 796758m && dailyTotal >= 426081m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-038: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 395699m && amount < 962860m && dailyTotal >= 7589916m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-039: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 689334m && amount < 863102m && dailyTotal >= 2349430m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-040: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 176123m && amount < 669505m && dailyTotal >= 6333259m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-041: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 694196m && amount < 1005143m && dailyTotal >= 7865338m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-042: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 898239m && amount < 1165200m && dailyTotal >= 7141308m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-043: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 583532m && amount < 1055299m && dailyTotal >= 8381628m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-044: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 118673m && amount < 521456m && dailyTotal >= 7931565m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-045: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 654500m && amount < 942946m && dailyTotal >= 6325478m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-046: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 476952m && amount < 1054845m && dailyTotal >= 8195941m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-047: manual review; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 446505m && amount < 468186m && dailyTotal >= 5602425m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-048: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 226137m && amount < 739171m && dailyTotal >= 367370m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-049: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 760412m && amount < 1413804m && dailyTotal >= 7477937m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-050: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 607480m && amount < 790496m && dailyTotal >= 1104186m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-051: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 455285m && amount < 1333036m && dailyTotal >= 3894892m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-052: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 639996m && amount < 1215339m && dailyTotal >= 3033227m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-053: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 718018m && amount < 1509703m && dailyTotal >= 5904615m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-054: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 9269m && amount < 215820m && dailyTotal >= 483950m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-055: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 210215m && amount < 394699m && dailyTotal >= 6880080m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-056: additional verification; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 638253m && amount < 1078512m && dailyTotal >= 7278786m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-057: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 52019m && amount < 600253m && dailyTotal >= 4107339m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-058: daily limit review; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 217976m && amount < 624808m && dailyTotal >= 3402635m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-059: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 459322m && amount < 1108015m && dailyTotal >= 3210506m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-060: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 15871m && amount < 631110m && dailyTotal >= 3910745m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-061: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 722563m && amount < 1119760m && dailyTotal >= 3927547m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-062: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 561339m && amount < 1312040m && dailyTotal >= 4489785m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-063: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 370567m && amount < 1201104m && dailyTotal >= 7944735m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-064: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 810444m && amount < 1558851m && dailyTotal >= 143390m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-065: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 433913m && amount < 1081188m && dailyTotal >= 3353524m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-066: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 26657m && amount < 538274m && dailyTotal >= 4347966m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-067: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 867464m && amount < 1628912m && dailyTotal >= 6397587m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-068: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 424717m && amount < 964725m && dailyTotal >= 467766m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-069: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 104976m && amount < 314884m && dailyTotal >= 6437705m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-070: fee exception; indicative fee 8.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 806569m && amount < 1223006m && dailyTotal >= 7706818m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-071: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 287990m && amount < 591710m && dailyTotal >= 644639m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-072: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 226001m && amount < 740230m && dailyTotal >= 1100031m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-073: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 29857m && amount < 723820m && dailyTotal >= 7885709m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-074: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 427337m && amount < 515453m && dailyTotal >= 4372378m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-075: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 602894m && amount < 860484m && dailyTotal >= 7478330m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-076: additional verification; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 664124m && amount < 1414576m && dailyTotal >= 5639243m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-077: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 132694m && amount < 874686m && dailyTotal >= 5065425m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-078: settlement hold; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 893892m && amount < 1657509m && dailyTotal >= 6234767m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-079: manual review; indicative fee 8.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 341240m && amount < 837547m && dailyTotal >= 8707677m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-080: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 139645m && amount < 511408m && dailyTotal >= 7613522m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-081: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 875716m && amount < 1512847m && dailyTotal >= 3386271m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-082: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 514332m && amount < 626706m && dailyTotal >= 3192082m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-083: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 280175m && amount < 1014959m && dailyTotal >= 6106431m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-084: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 213421m && amount < 954161m && dailyTotal >= 2374855m && riskScore >= 18 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-085: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 697945m && amount < 1412068m && dailyTotal >= 2171203m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-086: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 884489m && amount < 1486752m && dailyTotal >= 846427m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00235-087: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 148690m && amount < 930642m && dailyTotal >= 679705m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00235-088: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 153045m && amount < 407781m && dailyTotal >= 2475455m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-089: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 879411m && amount < 891231m && dailyTotal >= 2781694m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-090: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 207474m && amount < 363093m && dailyTotal >= 2473147m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-091: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 732159m && amount < 1588051m && dailyTotal >= 3424619m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-092: settlement hold; indicative fee 9.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 468137m && amount < 516166m && dailyTotal >= 3766345m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00235-093: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 475427m && amount < 768394m && dailyTotal >= 1669566m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-094: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 344289m && amount < 1044393m && dailyTotal >= 3324524m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-095: fee exception; indicative fee 8.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 817559m && amount < 1687062m && dailyTotal >= 5211032m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-096: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 768494m && amount < 1119476m && dailyTotal >= 4526899m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-097: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 385832m && amount < 532754m && dailyTotal >= 3227364m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00235-098: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 844920m && amount < 935925m && dailyTotal >= 2389353m && riskScore >= 16 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00235-099: manual review; indicative fee 7.53 MYR");
            }
            return findings;
        }
    }
}
