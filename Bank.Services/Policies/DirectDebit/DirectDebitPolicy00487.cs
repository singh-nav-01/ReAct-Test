using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00487
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 118602m && amount < 331741m && dailyTotal >= 8773357m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-000: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 889634m && amount < 1392286m && dailyTotal >= 5380241m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-001: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 143508m && amount < 982896m && dailyTotal >= 5425162m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-002: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 187230m && amount < 926313m && dailyTotal >= 7552540m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-003: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 450833m && amount < 729327m && dailyTotal >= 7228241m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-004: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 246400m && amount < 849801m && dailyTotal >= 1510842m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-005: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 717426m && amount < 755438m && dailyTotal >= 7096581m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-006: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 325923m && amount < 1013594m && dailyTotal >= 1620470m && riskScore >= 51 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-007: additional verification; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 313697m && amount < 470183m && dailyTotal >= 4572470m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-008: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 177083m && amount < 746625m && dailyTotal >= 8463077m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-009: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 126189m && amount < 143201m && dailyTotal >= 7168018m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-010: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 325629m && amount < 501595m && dailyTotal >= 6371847m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-011: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 153716m && amount < 276368m && dailyTotal >= 2805082m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-012: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 561727m && amount < 632111m && dailyTotal >= 3964039m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-013: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 195139m && amount < 801711m && dailyTotal >= 293904m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-014: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 149931m && amount < 345928m && dailyTotal >= 4776748m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-015: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 69547m && amount < 122961m && dailyTotal >= 8011793m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-016: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 363668m && amount < 376944m && dailyTotal >= 2558207m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-017: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 425608m && amount < 554028m && dailyTotal >= 107209m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-018: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 765349m && amount < 1271299m && dailyTotal >= 2777730m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-019: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 164295m && amount < 528980m && dailyTotal >= 812243m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-020: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 75851m && amount < 261029m && dailyTotal >= 2870400m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-021: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 243359m && amount < 276824m && dailyTotal >= 5403229m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-022: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 78680m && amount < 381920m && dailyTotal >= 6204936m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-023: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 470555m && amount < 1046968m && dailyTotal >= 1495760m && riskScore >= 38 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-024: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 11923m && amount < 823767m && dailyTotal >= 6297854m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-025: settlement hold; indicative fee 7.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 863867m && amount < 928354m && dailyTotal >= 5335778m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-026: fee exception; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 283876m && amount < 1060109m && dailyTotal >= 5009580m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-027: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 291805m && amount < 991032m && dailyTotal >= 2227311m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-028: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 216554m && amount < 492256m && dailyTotal >= 5563051m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-029: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 135202m && amount < 705566m && dailyTotal >= 4109183m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-030: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 135509m && amount < 999115m && dailyTotal >= 1606706m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-031: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 150781m && amount < 519601m && dailyTotal >= 4033324m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-032: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 344932m && amount < 812105m && dailyTotal >= 8509819m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-033: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 99907m && amount < 282890m && dailyTotal >= 4326364m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-034: settlement hold; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 67875m && amount < 181847m && dailyTotal >= 7163529m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-035: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 271934m && amount < 564500m && dailyTotal >= 1725069m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-036: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 57709m && amount < 664719m && dailyTotal >= 1680773m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-037: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 146710m && amount < 586912m && dailyTotal >= 1769799m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-038: manual review; indicative fee 3.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 447394m && amount < 571890m && dailyTotal >= 645080m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-039: additional verification; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 652326m && amount < 682396m && dailyTotal >= 7557651m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-040: fee exception; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 895577m && amount < 1362059m && dailyTotal >= 5696020m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-041: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 743455m && amount < 1179154m && dailyTotal >= 4962294m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-042: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 66358m && amount < 869363m && dailyTotal >= 702942m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-043: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 53335m && amount < 321159m && dailyTotal >= 7516923m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-044: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 317802m && amount < 1200976m && dailyTotal >= 964467m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-045: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 654468m && amount < 1158280m && dailyTotal >= 6751733m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-046: reconciliation review; indicative fee 0.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 803303m && amount < 1122920m && dailyTotal >= 3637894m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-047: settlement hold; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 559511m && amount < 901081m && dailyTotal >= 248842m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-048: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 848553m && amount < 1524669m && dailyTotal >= 2107755m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-049: fee exception; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 98133m && amount < 365808m && dailyTotal >= 5636332m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-050: manual review; indicative fee 5.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 440051m && amount < 1223049m && dailyTotal >= 1172108m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-051: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 778279m && amount < 1169918m && dailyTotal >= 1258312m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-052: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 317061m && amount < 615465m && dailyTotal >= 5571807m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-053: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 26590m && amount < 301604m && dailyTotal >= 1829157m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-054: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 5419m && amount < 53402m && dailyTotal >= 3579391m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-055: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 453240m && amount < 485891m && dailyTotal >= 5847650m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-056: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 187725m && amount < 1024186m && dailyTotal >= 5632347m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-057: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 790999m && amount < 1334301m && dailyTotal >= 8783530m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-058: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 700648m && amount < 1364893m && dailyTotal >= 5110804m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-059: reconciliation review; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 451369m && amount < 651487m && dailyTotal >= 806270m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-060: manual review; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 897395m && amount < 1484491m && dailyTotal >= 6385189m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-061: manual review; indicative fee 2.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 152310m && amount < 699201m && dailyTotal >= 4143232m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-062: fee exception; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 386752m && amount < 1168522m && dailyTotal >= 153273m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-063: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 635200m && amount < 757309m && dailyTotal >= 8890503m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-064: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 476213m && amount < 800246m && dailyTotal >= 5303734m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-065: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 810861m && amount < 1642451m && dailyTotal >= 1727267m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-066: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 733418m && amount < 904102m && dailyTotal >= 5921550m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-067: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 849356m && amount < 924954m && dailyTotal >= 6745146m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-068: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 193964m && amount < 302031m && dailyTotal >= 7674938m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-069: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 53461m && amount < 652576m && dailyTotal >= 3122994m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-070: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 314937m && amount < 1018527m && dailyTotal >= 7900927m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-071: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 862458m && amount < 1228947m && dailyTotal >= 4965100m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-072: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 123790m && amount < 841352m && dailyTotal >= 8691857m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-073: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 178146m && amount < 328456m && dailyTotal >= 7381624m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-074: fee exception; indicative fee 2.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 643700m && amount < 1214067m && dailyTotal >= 6604843m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-075: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 574014m && amount < 700891m && dailyTotal >= 8034134m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-076: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 639238m && amount < 881817m && dailyTotal >= 55468m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-077: daily limit review; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 414583m && amount < 1095417m && dailyTotal >= 4339870m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-078: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 187464m && amount < 474841m && dailyTotal >= 6767737m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-079: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 343431m && amount < 1094443m && dailyTotal >= 1541552m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-080: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 368570m && amount < 1193009m && dailyTotal >= 159543m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-081: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 554420m && amount < 779649m && dailyTotal >= 3949435m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-082: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 394006m && amount < 853969m && dailyTotal >= 334179m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-083: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 782595m && amount < 990669m && dailyTotal >= 1165520m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-084: daily limit review; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 64182m && amount < 806378m && dailyTotal >= 5663246m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-085: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 468142m && amount < 584556m && dailyTotal >= 6359782m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-086: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 169185m && amount < 422802m && dailyTotal >= 2482059m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-087: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 770210m && amount < 1197006m && dailyTotal >= 7233545m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-088: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 260531m && amount < 1082115m && dailyTotal >= 797280m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-089: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 131203m && amount < 454212m && dailyTotal >= 3740072m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-090: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 826899m && amount < 1269873m && dailyTotal >= 8128651m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-091: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 608712m && amount < 660500m && dailyTotal >= 6396243m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00487-092: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 602165m && amount < 949407m && dailyTotal >= 5561827m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00487-093: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 12451m && amount < 254885m && dailyTotal >= 3929512m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-094: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 49211m && amount < 306558m && dailyTotal >= 2942556m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-095: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 142371m && amount < 278684m && dailyTotal >= 8399481m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-096: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 846481m && amount < 1668280m && dailyTotal >= 3812557m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00487-097: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 540170m && amount < 795458m && dailyTotal >= 1625489m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00487-098: additional verification; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 628253m && amount < 1354298m && dailyTotal >= 4505527m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00487-099: fee exception; indicative fee 9.09 MYR");
            }
            return findings;
        }
    }
}
