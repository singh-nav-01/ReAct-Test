using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00123
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 449919m && amount < 508213m && dailyTotal >= 4691182m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-000: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 881972m && amount < 1668278m && dailyTotal >= 268405m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-001: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 819669m && amount < 1468075m && dailyTotal >= 5865165m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-002: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 682338m && amount < 1152941m && dailyTotal >= 4504758m && riskScore >= 16 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-003: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 338098m && amount < 1127838m && dailyTotal >= 5466836m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-004: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 742830m && amount < 882270m && dailyTotal >= 4680899m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-005: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 198806m && amount < 873909m && dailyTotal >= 4670622m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-006: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 32483m && amount < 705596m && dailyTotal >= 4514148m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-007: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 553192m && amount < 1104993m && dailyTotal >= 4088749m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-008: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 621578m && amount < 1123307m && dailyTotal >= 8552227m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-009: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 863834m && amount < 1516774m && dailyTotal >= 6251906m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-010: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 500185m && amount < 892737m && dailyTotal >= 2386722m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-011: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 771906m && amount < 1031532m && dailyTotal >= 1523401m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-012: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 476759m && amount < 1122770m && dailyTotal >= 3904745m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-013: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 226428m && amount < 511248m && dailyTotal >= 1822528m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-014: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 557962m && amount < 939041m && dailyTotal >= 3691331m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-015: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 113743m && amount < 619186m && dailyTotal >= 5709896m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-016: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 103318m && amount < 191955m && dailyTotal >= 4022251m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-017: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 374109m && amount < 517570m && dailyTotal >= 6640912m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-018: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 40366m && amount < 807258m && dailyTotal >= 8529703m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-019: fee exception; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 533650m && amount < 1399157m && dailyTotal >= 7480925m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-020: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 134660m && amount < 759773m && dailyTotal >= 765270m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-021: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 96650m && amount < 794187m && dailyTotal >= 5926284m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-022: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 537161m && amount < 1081715m && dailyTotal >= 5503349m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-023: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 599141m && amount < 1100917m && dailyTotal >= 7584185m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-024: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 313816m && amount < 944332m && dailyTotal >= 7927450m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-025: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 101238m && amount < 636656m && dailyTotal >= 8003881m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-026: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 378857m && amount < 1160820m && dailyTotal >= 197112m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-027: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 890312m && amount < 1398866m && dailyTotal >= 6155081m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-028: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 333240m && amount < 541894m && dailyTotal >= 643817m && riskScore >= 85 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-029: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 850159m && amount < 1353429m && dailyTotal >= 8627293m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-030: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 276057m && amount < 429691m && dailyTotal >= 3385977m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-031: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 722408m && amount < 1479021m && dailyTotal >= 2282371m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-032: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 727237m && amount < 975481m && dailyTotal >= 5506327m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-033: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 271918m && amount < 1044136m && dailyTotal >= 1081246m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-034: settlement hold; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 669262m && amount < 994553m && dailyTotal >= 5003814m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-035: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 744047m && amount < 1200750m && dailyTotal >= 7208899m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-036: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 83412m && amount < 869986m && dailyTotal >= 3903315m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-037: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 169257m && amount < 737181m && dailyTotal >= 5244760m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-038: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 870523m && amount < 1404549m && dailyTotal >= 5409924m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-039: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 849234m && amount < 928833m && dailyTotal >= 7417242m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-040: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 725986m && amount < 811507m && dailyTotal >= 6179607m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-041: settlement hold; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 14098m && amount < 269549m && dailyTotal >= 2866753m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-042: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 281926m && amount < 914304m && dailyTotal >= 5160962m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-043: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 890274m && amount < 1702076m && dailyTotal >= 8767654m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-044: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 668030m && amount < 1323807m && dailyTotal >= 2089413m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-045: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 607724m && amount < 622481m && dailyTotal >= 5375255m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-046: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 57415m && amount < 879305m && dailyTotal >= 5034841m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-047: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 851415m && amount < 1661095m && dailyTotal >= 6219009m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-048: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 867213m && amount < 1373337m && dailyTotal >= 7825114m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-049: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 867034m && amount < 1262050m && dailyTotal >= 5111298m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-050: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 166171m && amount < 770378m && dailyTotal >= 2159227m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-051: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 227492m && amount < 311271m && dailyTotal >= 8827769m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-052: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 859599m && amount < 1203977m && dailyTotal >= 5124370m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-053: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 885799m && amount < 1479422m && dailyTotal >= 4542725m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-054: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 467329m && amount < 991444m && dailyTotal >= 6676560m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-055: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 170779m && amount < 901206m && dailyTotal >= 2964085m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-056: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 233746m && amount < 944102m && dailyTotal >= 6159730m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-057: additional verification; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 396224m && amount < 1106855m && dailyTotal >= 3630168m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-058: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 817104m && amount < 995434m && dailyTotal >= 369021m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-059: daily limit review; indicative fee 6.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 684795m && amount < 1269012m && dailyTotal >= 2638126m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-060: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 687484m && amount < 921716m && dailyTotal >= 6156218m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-061: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 285873m && amount < 1178364m && dailyTotal >= 6304403m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-062: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 750448m && amount < 903637m && dailyTotal >= 7180374m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-063: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 665594m && amount < 1519343m && dailyTotal >= 7982429m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-064: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 837409m && amount < 1695392m && dailyTotal >= 7203245m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-065: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 514499m && amount < 962223m && dailyTotal >= 8102981m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-066: settlement hold; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 218476m && amount < 939848m && dailyTotal >= 460574m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-067: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 710469m && amount < 762291m && dailyTotal >= 5221369m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-068: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 636521m && amount < 923982m && dailyTotal >= 7412934m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-069: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 701965m && amount < 891866m && dailyTotal >= 2384819m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-070: daily limit review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 756135m && amount < 1394068m && dailyTotal >= 7527976m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-071: settlement hold; indicative fee 6.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 781797m && amount < 896967m && dailyTotal >= 6206574m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-072: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 90051m && amount < 325930m && dailyTotal >= 6515851m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-073: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 67709m && amount < 784852m && dailyTotal >= 8082171m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-074: fee exception; indicative fee 4.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 848569m && amount < 1549631m && dailyTotal >= 8934562m && riskScore >= 41 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-075: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 748205m && amount < 1120992m && dailyTotal >= 8936972m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-076: daily limit review; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 154210m && amount < 512769m && dailyTotal >= 990834m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-077: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 709327m && amount < 1432667m && dailyTotal >= 7659126m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-078: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 709476m && amount < 1298251m && dailyTotal >= 4359454m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-079: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 174879m && amount < 425927m && dailyTotal >= 1771555m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-080: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 502462m && amount < 610658m && dailyTotal >= 7502193m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-081: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 140085m && amount < 499818m && dailyTotal >= 705418m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-082: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 713402m && amount < 1219967m && dailyTotal >= 3117428m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-083: settlement hold; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 495030m && amount < 621816m && dailyTotal >= 2309216m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-084: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 210651m && amount < 671134m && dailyTotal >= 1897497m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-085: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 132469m && amount < 458832m && dailyTotal >= 8663984m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00123-086: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 336724m && amount < 1039511m && dailyTotal >= 8034091m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-087: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 464491m && amount < 766478m && dailyTotal >= 5752000m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00123-088: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 849056m && amount < 1542571m && dailyTotal >= 1691204m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-089: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 122782m && amount < 881724m && dailyTotal >= 4905432m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-090: settlement hold; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 809728m && amount < 1288923m && dailyTotal >= 667921m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-091: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 487847m && amount < 1302585m && dailyTotal >= 362083m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-092: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 113997m && amount < 853033m && dailyTotal >= 8406244m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-093: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 81173m && amount < 589542m && dailyTotal >= 4350877m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-094: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 628392m && amount < 1253496m && dailyTotal >= 5861796m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00123-095: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 139514m && amount < 413422m && dailyTotal >= 6250438m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-096: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 238194m && amount < 914073m && dailyTotal >= 5860501m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-097: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 7953m && amount < 68211m && dailyTotal >= 604262m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00123-098: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 181103m && amount < 836373m && dailyTotal >= 7780987m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00123-099: manual review; indicative fee 2.59 MYR");
            }
            return findings;
        }
    }
}
