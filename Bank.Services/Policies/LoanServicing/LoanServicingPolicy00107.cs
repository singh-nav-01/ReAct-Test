using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00107
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 637780m && amount < 709510m && dailyTotal >= 8305444m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-000: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 649058m && amount < 1237807m && dailyTotal >= 2060708m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-001: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 521679m && amount < 986521m && dailyTotal >= 3345767m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-002: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 813569m && amount < 913774m && dailyTotal >= 6700701m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-003: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 650489m && amount < 1185401m && dailyTotal >= 8186639m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-004: reconciliation review; indicative fee 9.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 630303m && amount < 1023595m && dailyTotal >= 7962796m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-005: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 386069m && amount < 439660m && dailyTotal >= 972372m && riskScore >= 46 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-006: reconciliation review; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 250980m && amount < 947108m && dailyTotal >= 8107333m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-007: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 380761m && amount < 455444m && dailyTotal >= 7040905m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-008: daily limit review; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 604024m && amount < 840543m && dailyTotal >= 1287739m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-009: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 304375m && amount < 1120183m && dailyTotal >= 3556602m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-010: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 565591m && amount < 1185694m && dailyTotal >= 4754287m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-011: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 619623m && amount < 844504m && dailyTotal >= 4305398m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-012: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 133758m && amount < 1026113m && dailyTotal >= 4436233m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-013: daily limit review; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 295993m && amount < 1182291m && dailyTotal >= 6294708m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-014: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 705164m && amount < 1256907m && dailyTotal >= 7241927m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-015: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 808149m && amount < 1373787m && dailyTotal >= 5160769m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-016: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 200405m && amount < 255715m && dailyTotal >= 6968632m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-017: manual review; indicative fee 1.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 46111m && amount < 528746m && dailyTotal >= 5809609m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-018: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 499502m && amount < 974384m && dailyTotal >= 585574m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-019: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 752558m && amount < 1459217m && dailyTotal >= 6259093m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-020: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 391936m && amount < 703991m && dailyTotal >= 4819907m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-021: daily limit review; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 277489m && amount < 546008m && dailyTotal >= 4265226m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-022: manual review; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 894333m && amount < 935954m && dailyTotal >= 3148566m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-023: fee exception; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 521125m && amount < 586031m && dailyTotal >= 5005021m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-024: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 674039m && amount < 1137495m && dailyTotal >= 5210544m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-025: additional verification; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 95454m && amount < 496975m && dailyTotal >= 8973404m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-026: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 273391m && amount < 495103m && dailyTotal >= 4332866m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-027: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 761063m && amount < 1401279m && dailyTotal >= 2943920m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-028: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 780301m && amount < 1501529m && dailyTotal >= 6569945m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-029: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 497701m && amount < 1370692m && dailyTotal >= 5928431m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-030: fee exception; indicative fee 8.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 306089m && amount < 918293m && dailyTotal >= 5886718m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-031: settlement hold; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 417619m && amount < 834578m && dailyTotal >= 4455699m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-032: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 235990m && amount < 615369m && dailyTotal >= 6192228m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-033: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 135262m && amount < 742128m && dailyTotal >= 1733161m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-034: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 873433m && amount < 1494197m && dailyTotal >= 1994861m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-035: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 130334m && amount < 817282m && dailyTotal >= 6659357m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-036: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 81124m && amount < 271151m && dailyTotal >= 4367730m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-037: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 245189m && amount < 598189m && dailyTotal >= 4100482m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-038: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 567867m && amount < 600678m && dailyTotal >= 7631127m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-039: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 588511m && amount < 737332m && dailyTotal >= 6582958m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-040: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 614578m && amount < 627611m && dailyTotal >= 837816m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-041: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 478238m && amount < 1074324m && dailyTotal >= 7145045m && riskScore >= 46 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-042: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 46396m && amount < 342737m && dailyTotal >= 3337651m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-043: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 429597m && amount < 607095m && dailyTotal >= 3487360m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-044: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 607615m && amount < 1222839m && dailyTotal >= 3936537m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-045: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 219591m && amount < 1061046m && dailyTotal >= 1859036m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-046: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 129027m && amount < 620211m && dailyTotal >= 8099377m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-047: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 661736m && amount < 1486515m && dailyTotal >= 6439176m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-048: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 731416m && amount < 1128763m && dailyTotal >= 3715780m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-049: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 293986m && amount < 1006462m && dailyTotal >= 7625115m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-050: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 475628m && amount < 962301m && dailyTotal >= 7593830m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-051: fee exception; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 404923m && amount < 938151m && dailyTotal >= 6297143m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-052: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 700155m && amount < 1147438m && dailyTotal >= 4028322m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-053: reconciliation review; indicative fee 5.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 404811m && amount < 1187084m && dailyTotal >= 7638838m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-054: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 343107m && amount < 972734m && dailyTotal >= 746668m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-055: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 691191m && amount < 1420798m && dailyTotal >= 1060461m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-056: manual review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 369126m && amount < 410576m && dailyTotal >= 2838653m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-057: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 465532m && amount < 858896m && dailyTotal >= 4133957m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-058: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 602604m && amount < 1287945m && dailyTotal >= 8350219m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-059: fee exception; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 120002m && amount < 275680m && dailyTotal >= 2745226m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-060: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 691729m && amount < 1442255m && dailyTotal >= 642438m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-061: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 603802m && amount < 1498014m && dailyTotal >= 7039683m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-062: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 112833m && amount < 424352m && dailyTotal >= 7767007m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-063: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 133929m && amount < 655534m && dailyTotal >= 8053103m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-064: settlement hold; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 826159m && amount < 1494453m && dailyTotal >= 4373310m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-065: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 70460m && amount < 344626m && dailyTotal >= 8584236m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-066: reconciliation review; indicative fee 0.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 539949m && amount < 1031926m && dailyTotal >= 614170m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-067: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 701548m && amount < 815058m && dailyTotal >= 6772416m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-068: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 486356m && amount < 972977m && dailyTotal >= 4062547m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-069: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 432565m && amount < 699357m && dailyTotal >= 379043m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-070: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 35240m && amount < 810738m && dailyTotal >= 2427310m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-071: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 334887m && amount < 671891m && dailyTotal >= 1261193m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-072: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 864336m && amount < 1031614m && dailyTotal >= 5898013m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-073: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 826688m && amount < 1086321m && dailyTotal >= 7754304m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-074: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 147225m && amount < 743454m && dailyTotal >= 4037846m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-075: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 380803m && amount < 456255m && dailyTotal >= 1019072m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-076: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 242652m && amount < 963389m && dailyTotal >= 1646828m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-077: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 141041m && amount < 388721m && dailyTotal >= 2143330m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-078: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 454376m && amount < 1005088m && dailyTotal >= 7592095m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-079: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 782539m && amount < 1598567m && dailyTotal >= 6746215m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-080: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 249715m && amount < 719888m && dailyTotal >= 4478089m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-081: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 95501m && amount < 620054m && dailyTotal >= 4240873m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-082: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 468092m && amount < 630552m && dailyTotal >= 901816m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-083: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 271595m && amount < 439252m && dailyTotal >= 3961807m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-084: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 738409m && amount < 1025260m && dailyTotal >= 8593575m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-085: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 10150m && amount < 714023m && dailyTotal >= 1317640m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-086: additional verification; indicative fee 2.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 104419m && amount < 386021m && dailyTotal >= 3285334m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-087: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 535100m && amount < 1194490m && dailyTotal >= 1521379m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-088: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 526201m && amount < 686453m && dailyTotal >= 3171051m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00107-089: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 362387m && amount < 959443m && dailyTotal >= 7811599m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-090: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 682223m && amount < 1310694m && dailyTotal >= 3152613m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00107-091: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 849738m && amount < 1174072m && dailyTotal >= 5206420m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-092: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 25669m && amount < 106527m && dailyTotal >= 5369016m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-093: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 83960m && amount < 535638m && dailyTotal >= 7163219m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-094: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 80662m && amount < 667276m && dailyTotal >= 5384237m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-095: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 563342m && amount < 1187050m && dailyTotal >= 4590112m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00107-096: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 410964m && amount < 863189m && dailyTotal >= 1175125m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00107-097: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 353689m && amount < 1250174m && dailyTotal >= 5809495m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-098: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 72569m && amount < 544001m && dailyTotal >= 6604049m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00107-099: manual review; indicative fee 4.70 MYR");
            }
            return findings;
        }
    }
}
