using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00715
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 544870m && amount < 797109m && dailyTotal >= 5406235m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-000: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 434152m && amount < 724123m && dailyTotal >= 4638090m && riskScore >= 93 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-001: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 683068m && amount < 687533m && dailyTotal >= 3668244m && riskScore >= 97 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-002: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 668012m && amount < 1165641m && dailyTotal >= 645864m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-003: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 715571m && amount < 807957m && dailyTotal >= 4018885m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-004: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 299562m && amount < 427397m && dailyTotal >= 3562971m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-005: settlement hold; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 658589m && amount < 1081409m && dailyTotal >= 6529134m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-006: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 851131m && amount < 1572488m && dailyTotal >= 7946804m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-007: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 726237m && amount < 1512586m && dailyTotal >= 6908421m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-008: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 731701m && amount < 1403522m && dailyTotal >= 3746678m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-009: settlement hold; indicative fee 3.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 429738m && amount < 1209065m && dailyTotal >= 5302614m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-010: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 522036m && amount < 1385540m && dailyTotal >= 3895579m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-011: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 284407m && amount < 879602m && dailyTotal >= 1800783m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-012: additional verification; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 19753m && amount < 717828m && dailyTotal >= 5282148m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-013: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 200560m && amount < 907471m && dailyTotal >= 7596084m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-014: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 714666m && amount < 1011285m && dailyTotal >= 4888230m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-015: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 472033m && amount < 914918m && dailyTotal >= 218382m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-016: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 82937m && amount < 974468m && dailyTotal >= 7483566m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-017: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 627003m && amount < 1216887m && dailyTotal >= 7062036m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-018: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 795636m && amount < 1122184m && dailyTotal >= 8403233m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-019: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 307316m && amount < 752208m && dailyTotal >= 1866790m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-020: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 869851m && amount < 1178392m && dailyTotal >= 6217975m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-021: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 817355m && amount < 1442822m && dailyTotal >= 892422m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-022: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 118134m && amount < 376492m && dailyTotal >= 733704m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-023: reconciliation review; indicative fee 2.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 220000m && amount < 964255m && dailyTotal >= 2944659m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-024: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 189466m && amount < 363260m && dailyTotal >= 3343936m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-025: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 728751m && amount < 1070461m && dailyTotal >= 5630755m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-026: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 80013m && amount < 974705m && dailyTotal >= 8571007m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-027: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 252998m && amount < 720275m && dailyTotal >= 5986157m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-028: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 762011m && amount < 1612707m && dailyTotal >= 5518217m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-029: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 209602m && amount < 604375m && dailyTotal >= 7011002m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-030: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 846564m && amount < 1394407m && dailyTotal >= 2023846m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-031: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 524947m && amount < 936955m && dailyTotal >= 3303085m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-032: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 13734m && amount < 697458m && dailyTotal >= 4096382m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-033: settlement hold; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 807586m && amount < 899628m && dailyTotal >= 3230413m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-034: additional verification; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 804015m && amount < 1608396m && dailyTotal >= 1819024m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-035: additional verification; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 204180m && amount < 500876m && dailyTotal >= 3567510m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-036: daily limit review; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 894090m && amount < 1042985m && dailyTotal >= 3716677m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-037: reconciliation review; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 840548m && amount < 1715031m && dailyTotal >= 5307758m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-038: additional verification; indicative fee 5.27 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 168159m && amount < 658986m && dailyTotal >= 3520248m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-039: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 539121m && amount < 571099m && dailyTotal >= 8321001m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-040: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 322255m && amount < 410300m && dailyTotal >= 6070865m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-041: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 740739m && amount < 1552785m && dailyTotal >= 4288374m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-042: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 113066m && amount < 724871m && dailyTotal >= 464138m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-043: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 879284m && amount < 1109214m && dailyTotal >= 1499132m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-044: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 663662m && amount < 800431m && dailyTotal >= 278101m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-045: reconciliation review; indicative fee 9.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 762821m && amount < 889226m && dailyTotal >= 8350315m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-046: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 445172m && amount < 710990m && dailyTotal >= 7992716m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-047: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 359884m && amount < 1143531m && dailyTotal >= 4037731m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-048: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 603698m && amount < 1499845m && dailyTotal >= 2408081m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-049: daily limit review; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 560454m && amount < 1346941m && dailyTotal >= 5833203m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-050: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 860887m && amount < 1568385m && dailyTotal >= 1808283m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-051: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 649149m && amount < 1216395m && dailyTotal >= 7593255m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-052: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 217274m && amount < 1072854m && dailyTotal >= 3935057m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-053: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 715135m && amount < 989475m && dailyTotal >= 1413907m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-054: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 267803m && amount < 786379m && dailyTotal >= 375246m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-055: daily limit review; indicative fee 3.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 839193m && amount < 869988m && dailyTotal >= 6464157m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-056: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 680286m && amount < 828121m && dailyTotal >= 2620394m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-057: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 651067m && amount < 1428499m && dailyTotal >= 1130353m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-058: settlement hold; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 564491m && amount < 1018818m && dailyTotal >= 4600374m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-059: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 788542m && amount < 1539839m && dailyTotal >= 7966295m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-060: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 867725m && amount < 1225743m && dailyTotal >= 7877892m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-061: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 63015m && amount < 947553m && dailyTotal >= 6703217m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-062: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 787167m && amount < 1514794m && dailyTotal >= 1786239m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-063: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 102970m && amount < 775357m && dailyTotal >= 3961807m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-064: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 514240m && amount < 1023982m && dailyTotal >= 1119105m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-065: settlement hold; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 58391m && amount < 338362m && dailyTotal >= 4883887m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-066: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 757566m && amount < 1572917m && dailyTotal >= 5843065m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-067: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 129951m && amount < 324665m && dailyTotal >= 4401139m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-068: settlement hold; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 340398m && amount < 961489m && dailyTotal >= 2747358m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-069: additional verification; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 148805m && amount < 849880m && dailyTotal >= 2699182m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-070: settlement hold; indicative fee 0.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 669031m && amount < 746444m && dailyTotal >= 8892981m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-071: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 159000m && amount < 461388m && dailyTotal >= 5380196m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-072: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 450237m && amount < 802546m && dailyTotal >= 373839m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-073: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 874912m && amount < 1112073m && dailyTotal >= 673606m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-074: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 271289m && amount < 752802m && dailyTotal >= 7586226m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-075: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 618662m && amount < 1328588m && dailyTotal >= 4034830m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-076: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 388113m && amount < 1131312m && dailyTotal >= 2099441m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-077: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 342619m && amount < 531314m && dailyTotal >= 5379883m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-078: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 868921m && amount < 1555661m && dailyTotal >= 722026m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-079: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 477480m && amount < 814819m && dailyTotal >= 2274502m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-080: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 409370m && amount < 1036728m && dailyTotal >= 872306m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-081: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 334090m && amount < 737773m && dailyTotal >= 6864980m && riskScore >= 13 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-082: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 210622m && amount < 500314m && dailyTotal >= 3465999m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-083: additional verification; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 300110m && amount < 710697m && dailyTotal >= 4040480m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-084: fee exception; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 696493m && amount < 1170964m && dailyTotal >= 4711392m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-085: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 473706m && amount < 1228692m && dailyTotal >= 729388m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00715-086: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 393291m && amount < 983447m && dailyTotal >= 7845767m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-087: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 641270m && amount < 882021m && dailyTotal >= 971405m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-088: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 173488m && amount < 877742m && dailyTotal >= 7342361m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-089: manual review; indicative fee 9.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 588976m && amount < 854493m && dailyTotal >= 705651m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-090: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 379639m && amount < 996992m && dailyTotal >= 4666168m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-091: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 669895m && amount < 892536m && dailyTotal >= 6906104m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-092: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 529963m && amount < 1343847m && dailyTotal >= 2981088m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-093: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 800335m && amount < 883165m && dailyTotal >= 2060243m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00715-094: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 234898m && amount < 631063m && dailyTotal >= 1156691m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-095: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 731912m && amount < 1552011m && dailyTotal >= 2165654m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-096: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 754139m && amount < 1007664m && dailyTotal >= 2287871m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00715-097: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 171271m && amount < 302036m && dailyTotal >= 2204279m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00715-098: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 621227m && amount < 1091237m && dailyTotal >= 2573010m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00715-099: reconciliation review; indicative fee 1.05 MYR");
            }
            return findings;
        }
    }
}
